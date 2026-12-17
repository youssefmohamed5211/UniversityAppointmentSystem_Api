using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.MeetingDTOs;
using UniversityAppointmentSystem.Application.Specification;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Service
{
    public class MeetingService : IMeetingService
    {
        private readonly IUnitOfWork unitOfWork;

        private readonly ICurrentUserService currentUserService;
        private readonly IMapper mapper;
        private readonly INotificationRecipientService notificationRecipientService;
        public MeetingService(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IMapper mapper, INotificationRecipientService notificationRecipientService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.mapper = mapper;
            this.notificationRecipientService = notificationRecipientService;
        }

        public async Task<Result<bool>> AddAttendeesAsync(int meetingId, AddAttendeeDto dto)
        {
            var meeting = await unitOfWork.GetRepository<Meeting, int>().GetByIdAsync(meetingId);
            if (meeting == null)
                return Result<bool>.Fail(Error.NotFound("Meeting.NotFound", "Meeting not found"));

            if (currentUserService.Role != "Admin" && meeting.StaffId != currentUserService.UserId)
                return Result<bool>.Fail(Error.Failure("You can only modify your own meetings"));

            var current = (await unitOfWork.GetRepository<MeetingAttendee, int>()
                                            .GetAllAsync(new MeetingAttendeeSpecification(meetingId))).ToList();
            var currentIds = current.Select(a => a.StudentId).ToHashSet();

            var newIds = dto.StudentIds.Distinct().Where(id => !currentIds.Contains(id)).ToList();
            if (newIds.Count == 0)
                return Result<bool>.Fail(Error.Failure("All students are already in this meeting"));

            foreach (var id in newIds)
            {
                var exists = await unitOfWork.GetRepository<Student, int>().AnyAsync(s => s.Id == id && s.IsActive);
                if (!exists)
                    return Result<bool>.Fail(Error.Failure($"Student with id {id} not found or inactive"));
            }

            if (meeting.OfficeId.HasValue)
            {
                var office = await unitOfWork.GetRepository<Office, int>().GetByIdAsync(meeting.OfficeId.Value);
                if (office != null && current.Count + newIds.Count + 1 > office.Capacity)
                    return Result<bool>.Fail(Error.Failure($"Office capacity is {office.Capacity} people"));
            }

            foreach (var id in newIds)
                unitOfWork.GetRepository<MeetingAttendee, int>().add(new MeetingAttendee { MeetingId = meetingId, StudentId = id });

            var rows = await unitOfWork.SaveChangesAsync();
            if (rows <= 0)
                return Result<bool>.Fail(Error.Failure("Failed to add attendees"));

            await notificationRecipientService.SendAsync(
                newIds,
                $"New Meeting: {meeting.Title}",
                $"You were added to a meeting on {meeting.StartTime:MMM dd} at {meeting.StartTime:HH:mm}.",
                currentUserService.UserId);

            return Result<bool>.Ok(true);
        }

        public async  Task<Result<bool>> CreateMeetingAsync(CreateMeetingDto dto)
        {
            if (dto.EndTime <= dto.StartTime)
                return Result<bool>.Fail(Error.Failure("End time must be after start time"));

            if (dto.StartTime <= DateTime.Now)
                return Result<bool>.Fail(Error.Failure("Meeting must be in the future"));

            if (string.IsNullOrEmpty(dto.OnlineLink) && dto.OfficeId == null)
                return Result<bool>.Fail(Error.Failure("Meeting should contain an online link if online or OfficeId if offline"));


            if (dto.OfficeId.HasValue)
            {
                var office = await unitOfWork.GetRepository<Office, int>().GetByIdAsync(dto.OfficeId.Value);
                if (office == null || !office.IsActive)
                    return Result<bool>.Fail(Error.Failure("There is no office with this id or the office is not active now"));
            }


            var studentIds = dto.StudentIds.Distinct().ToList();
            foreach (var studentId in studentIds)
            {
                var exist = await unitOfWork.GetRepository<Student, int>()
                    .AnyAsync(x => x.Id == studentId && x.IsActive);
                if (!exist)
                    return Result<bool>.Fail(Error.Failure($"Student with id {studentId} not found or inactive"));
            }

            var overlap = await unitOfWork.GetRepository<Meeting, int>().AnyAsync(m =>
                m.StaffId == currentUserService.UserId &&
                m.Status != Domain.Entities.Enums.MeetingStatus.Cancelled &&
                dto.StartTime < m.EndTime &&
                dto.EndTime > m.StartTime);
            if (overlap)
                return Result<bool>.Fail(Error.Failure("You have another meeting at this time"));

            var meeting = new Meeting
            {
                CourseId = dto.CourseId,
                CreatedAt = DateTime.Now,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Title = dto.Title,
                Description = dto.Description,
                OnlineLink = dto.OnlineLink,
                Attendees = studentIds.Select(id => new MeetingAttendee { StudentId = id }).ToList(),
                Status = Domain.Entities.Enums.MeetingStatus.Scheduled,
                OfficeId = dto.OfficeId,
                StaffId = currentUserService.UserId,
            };

            unitOfWork.GetRepository<Meeting, int>().add(meeting);
            var rows = await unitOfWork.SaveChangesAsync();
            if (rows == 0)
                return Result<bool>.Fail(Error.Failure("Failed to add meeting"));


            await notificationRecipientService.SendAsync(
                studentIds,
                $"New Meeting: {meeting.Title}",
                $"You are invited to a meeting on {meeting.StartTime:MMM dd} at {meeting.StartTime:HH:mm}.",
                currentUserService.UserId);

            return Result<bool>.Ok(true);
        }

        public async Task<Result<bool>> DeleteMeetingAsync(int meetingId)
        {
            var meeting = await unitOfWork.GetRepository<Meeting, int>().GetByIdAsync(meetingId);
            if (meeting == null)
                return Result<bool>.Fail(Error.NotFound("Meeting.NotFound", "Meeting not found"));

            if (currentUserService.Role != "Admin" && meeting.StaffId != currentUserService.UserId)
                return Result<bool>.Fail(Error.Failure("You can only delete your own meetings"));


            var hasRequirements = await unitOfWork.GetRepository<Requirment, int>().AnyAsync(r => r.MeetingId == meetingId);
            if (hasRequirements)
                return Result<bool>.Fail(Error.Failure("Meeting has requirements. Delete them first"));


            var attendees = (await unitOfWork.GetRepository<MeetingAttendee, int>()
                                              .GetAllAsync(new MeetingAttendeeSpecification(meetingId))).ToList();
            var attendeeIds = attendees.Select(a => a.StudentId).ToList();

            foreach (var attendee in attendees)
                unitOfWork.GetRepository<MeetingAttendee, int>().delete(attendee);

            unitOfWork.GetRepository<Meeting, int>().delete(meeting);
            var rows = await unitOfWork.SaveChangesAsync();
            if (rows <= 0)
                return Result<bool>.Fail(Error.Failure("Failed to delete meeting"));

            if (attendeeIds.Count > 0)
                await notificationRecipientService.SendAsync(
                    attendeeIds,
                    $"Meeting Cancelled: {meeting.Title}",
                    $"The meeting on {meeting.StartTime:MMM dd} at {meeting.StartTime:HH:mm} was cancelled.",
                    currentUserService.UserId);

            return Result<bool>.Ok(true);
        }

        public async Task<Result<IReadOnlyList<MeetingDto>>> GetAllMeetingsAsync(MeetingQueryParam param)
        {
            var spec = new MeetingSpecification(param);
            var meetings = await unitOfWork.GetRepository<Meeting, int>().GetAllAsync(spec);
            var mapped = mapper.Map<List<MeetingDto>>(meetings);
            return Result<IReadOnlyList<MeetingDto>>.Ok(mapped);
        }

        public async Task<Result<MeetingDto>> GetMeetingByIdAsync(int meetingId)
        {
            var spec = new MeetingSpecification(meetingId);
            var meeting = await unitOfWork.GetRepository<Meeting, int>().GetByIdAsync(spec);
            if (meeting == null)
                return Result<MeetingDto>.Fail(Error.NotFound("Meeting.NotFound", "Meeting not found"));

            bool isAdmin = currentUserService.Role == "Admin";
            bool isOwner = meeting.StaffId == currentUserService.UserId;
            bool isAttendee = meeting.Attendees.Any(a => a.StudentId == currentUserService.UserId);

            if (!isAdmin && !isOwner && !isAttendee)
                return Result<MeetingDto>.Fail(Error.NotFound("Meeting.NotFound", "Meeting not found"));

            var dto = mapper.Map<MeetingDto>(meeting);
            var speec = new MeetingAttendeeSpecification(meetingId);
            var attendees = await unitOfWork.GetRepository<MeetingAttendee, int>()
                                             .GetAllAsync(speec);
            dto.Attendees = mapper.Map<List<MeetingAttendeeDto>>(attendees);

            return Result<MeetingDto>.Ok(dto);
        }

        public async Task<Result<IReadOnlyList<MeetingDto>>> GetMyMeetingsAsync(MeetingQueryParam param)
        {
            if (currentUserService.Role == "Student")
                param.StudentId = currentUserService.UserId;
            else if (currentUserService.Role == "Staff")
                param.StaffId = currentUserService.UserId;
            var spec = new MeetingSpecification(param);
            var mymeetings = await unitOfWork.GetRepository<Meeting, int>().GetAllAsync(spec);
            var mapped = mapper.Map<List<MeetingDto>>(mymeetings);
            return Result<IReadOnlyList<MeetingDto>>.Ok(mapped);
        }

        public async Task<Result<bool>> RemoveAttendeeAsync(int meetingId, int studentId)
        {
            var meeting = await unitOfWork.GetRepository<Meeting, int>().GetByIdAsync(meetingId);
            if (meeting == null)
                return Result<bool>.Fail(Error.NotFound("Meeting.NotFound", "Meeting not found"));
            if (currentUserService.Role != "Admin" && meeting.StaffId != currentUserService.UserId)
                return Result<bool>.Fail(Error.Failure("You can only modify your own meetings"));

            var repository = unitOfWork.GetRepository<MeetingAttendee, int>();
            var attendee = (await repository.GetAllAsync())
                .FirstOrDefault(a => a.MeetingId == meetingId && a.StudentId == studentId);
            if (attendee == null)
                return Result<bool>.Fail(Error.NotFound("Attendee.NotFound", "This student is not in the meeting"));

            repository.delete(attendee);
            return await unitOfWork.SaveChangesAsync() > 0
                ? Result<bool>.Ok(true)
                : Result<bool>.Fail(Error.Failure("Failed to remove the student"));
        }

        public async Task<Result<bool>> UpdateMeetingAsync(int meetingId, CreateMeetingDto dto)
        {
            var meeting = await unitOfWork.GetRepository<Meeting, int>().GetByIdAsync(meetingId);
            if (meeting == null)
                return Result<bool>.Fail(Error.NotFound("Meeting.NotFound", "Meeting not found"));
            if (currentUserService.Role != "Admin" && meeting.StaffId != currentUserService.UserId)
                return Result<bool>.Fail(Error.Failure("You can only modify your own meetings"));
            if (dto.EndTime <= dto.StartTime)
                return Result<bool>.Fail(Error.Failure("The meeting must end after it starts"));
            if (dto.StartTime <= DateTime.Now)
                return Result<bool>.Fail(Error.Failure("The meeting must be in the future"));
            if (string.IsNullOrEmpty(dto.OnlineLink) && dto.OfficeId == null)
                return Result<bool>.Fail(Error.Failure("Choose an office or add an online link"));
            if (dto.OfficeId.HasValue)
            {
                var office = await unitOfWork.GetRepository<Office, int>().GetByIdAsync(dto.OfficeId.Value);
                if (office == null || !office.IsActive)
                    return Result<bool>.Fail(Error.Failure("Office not found or inactive"));
            }

            var studentIds = dto.StudentIds.Distinct().ToList();
            if (studentIds.Count == 0)
                return Result<bool>.Fail(Error.Failure("Invite at least one student"));
            foreach (var id in studentIds)
            {
                if (!await unitOfWork.GetRepository<Student, int>().AnyAsync(s => s.Id == id && s.IsActive))
                    return Result<bool>.Fail(Error.Failure("One of the students was not found or is inactive"));
            }

            var staffId = meeting.StaffId;
            var overlap = await unitOfWork.GetRepository<Meeting, int>().AnyAsync(m =>
                m.Id != meetingId && m.StaffId == staffId &&
                m.Status != Domain.Entities.Enums.MeetingStatus.Cancelled &&
                dto.StartTime < m.EndTime && dto.EndTime > m.StartTime);
            if (overlap)
                return Result<bool>.Fail(Error.Failure("You already have a meeting at this time"));

            meeting.Title = dto.Title;
            meeting.Description = dto.Description;
            meeting.StartTime = dto.StartTime;
            meeting.EndTime = dto.EndTime;
            meeting.OnlineLink = dto.OnlineLink;
            meeting.OfficeId = dto.OfficeId;
            meeting.CourseId = dto.CourseId;
            unitOfWork.GetRepository<Meeting, int>().udpate(meeting);

            var repository = unitOfWork.GetRepository<MeetingAttendee, int>();
            var current = (await repository.GetAllAsync()).Where(a => a.MeetingId == meetingId).ToList();
            var currentIds = current.Select(a => a.StudentId).ToList();
            var removed = current.Where(a => !studentIds.Contains(a.StudentId)).ToList();
            var added = studentIds.Except(currentIds).ToList();

            foreach (var attendee in removed)
                repository.delete(attendee);
            foreach (var id in added)
                repository.add(new MeetingAttendee { MeetingId = meetingId, StudentId = id });

            if (await unitOfWork.SaveChangesAsync() <= 0)
                return Result<bool>.Fail(Error.Failure("Failed to update the meeting"));

            var when = $"{meeting.StartTime:MMM dd} at {meeting.StartTime:HH:mm}";
            var groups = new[]
            {
                (Ids: added, Title: "New Meeting", Text: $"You are invited to a meeting on {when}."),
                (Ids: studentIds.Intersect(currentIds).ToList(), Title: "Meeting Updated", Text: $"The meeting is now on {when}."),
                (Ids: removed.Select(a => a.StudentId).ToList(), Title: "Removed from Meeting", Text: "You are no longer invited.")
            };
            foreach (var group in groups.Where(g => g.Ids.Count > 0))
                await notificationRecipientService.SendAsync(group.Ids, $"{group.Title}: {meeting.Title}", group.Text, meeting.StaffId);

            return Result<bool>.Ok(true);
        }

        public async Task<Result<IReadOnlyList<MeetingStudentDto>>> GetInvitableStudentsAsync()
        {
            var students = await unitOfWork.GetRepository<Student, int>().GetAllAsync();
            var list = students
                .Where(s => s.IsActive)
                .Select(s => new MeetingStudentDto
                {
                    Id = s.Id,
                    Name = $"{s.FirstName} {s.LastName}".Trim(),
                    AcademicLevel = s.AcademicLevel.ToString()
                })
                .OrderBy(s => s.Name)
                .ToList();

            return Result<IReadOnlyList<MeetingStudentDto>>.Ok(list);
        }
    }
}
