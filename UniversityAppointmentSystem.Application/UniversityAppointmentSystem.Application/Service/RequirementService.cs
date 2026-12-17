using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.RequirmentsDTOs;
using UniversityAppointmentSystem.Application.Specification;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Service
{
    public class RequirementService:IRequirementService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService currentUserService;
        private readonly INotificationRecipientService notificationService;

        public RequirementService(IUnitOfWork unitOfWork, IMapper mapper,
                                  ICurrentUserService currentUserService,
                                  INotificationRecipientService notificationService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            this.currentUserService = currentUserService;
            this.notificationService = notificationService;
        }

        public async Task<Result<bool>> CreateRequirementAsync(CreateRequirementDto dto)
        {
            var meeting = await _unitOfWork.GetRepository<Meeting, int>().GetByIdAsync(dto.MeetingId);
            if (meeting == null)
                return Result<bool>.Fail(Error.NotFound("Meeting.NotFound", "Meeting not found"));

            if (currentUserService.Role != "Admin" && meeting.StaffId != currentUserService.UserId)
                return Result<bool>.Fail(Error.Failure("You can only add requirements to your own meetings"));


            if (dto.DueDate <= DateTime.Now)
                return Result<bool>.Fail(Error.Failure("Due date must be in the future"));

            var requirement = _mapper.Map<Requirment>(dto);
            _unitOfWork.GetRepository<Requirment, int>().add(requirement);
            var rows = await _unitOfWork.SaveChangesAsync();
            if (rows <= 0)
                return Result<bool>.Fail(Error.Failure("Failed to create requirement"));


            var attendees = await _unitOfWork.GetRepository<MeetingAttendee, int>()
                                             .GetAllAsync(new MeetingAttendeeSpecification(dto.MeetingId));
            var studentIds = attendees.Select(a => a.StudentId).ToList();

            if (studentIds.Count > 0)
                await notificationService.SendAsync(
                    studentIds,
                    $"New Requirement: {requirement.Title}",
                    $"A new requirement was added to '{meeting.Title}'. Due {requirement.DueDate:MMM dd}.",
                    currentUserService.UserId);

            return Result<bool>.Ok(true);
        }


        public async Task<Result<bool>> DeleteRequirementAsync(int requirementId)
        {
            var requirement = await _unitOfWork.GetRepository<Requirment, int>()
                                               .GetByIdAsync(new RequirementSpecification(requirementId));
            if (requirement == null)
                return Result<bool>.Fail(Error.NotFound("Requirement.NotFound", "Requirement not found"));

            if (currentUserService.Role != "Admin" && requirement.Meeting.StaffId != currentUserService.UserId)
                return Result<bool>.Fail(Error.Failure("You can only delete your own requirements"));

   
            var hasSubmissions = await _unitOfWork.GetRepository<StudentSubmission, int>()
                                                  .AnyAsync(s => s.RequirementId == requirementId);
            if (hasSubmissions)
                return Result<bool>.Fail(Error.Failure("Requirement has submissions and cannot be deleted"));

            _unitOfWork.GetRepository<Requirment, int>().delete(requirement);
            var rows = await _unitOfWork.SaveChangesAsync();

            return rows > 0
                ? Result<bool>.Ok(true)
                : Result<bool>.Fail(Error.Failure("Failed to delete requirement"));
        }


        public async Task<Result<IReadOnlyList<RequirementDto>>> GetRequirementsByMeetingAsync(int meetingId)
        {
            var meeting = await _unitOfWork.GetRepository<Meeting, int>().GetByIdAsync(new MeetingSpecification(meetingId));
            if (meeting == null)
                return Result<IReadOnlyList<RequirementDto>>.Fail(Error.NotFound("Meeting.NotFound", "Meeting not found"));

            var userId = currentUserService.UserId;
            bool isAdmin = currentUserService.Role == "Admin";
            bool isOwner = meeting.StaffId == userId;
            bool isAttendee = meeting.Attendees.Any(a => a.StudentId == userId);

            if (!isAdmin && !isOwner && !isAttendee)
                return Result<IReadOnlyList<RequirementDto>>.Fail(Error.NotFound("Meeting.NotFound", "Meeting not found"));

            var requirements = await _unitOfWork.GetRepository<Requirment, int>()
                                                .GetAllAsync(new RequirementSpecification(meetingId, null, null));

            var mapped = _mapper.Map<List<RequirementDto>>(requirements);
            return Result<IReadOnlyList<RequirementDto>>.Ok(mapped);
        }


        public async Task<Result<IReadOnlyList<RequirementDto>>> GetMyRequirementsAsync()
        {
            var userId = currentUserService.UserId;

            var spec = currentUserService.Role == "Staff"
                ? new RequirementSpecification(null, userId, null)    
                : new RequirementSpecification(null, null, userId);    

            var requirements = await _unitOfWork.GetRepository<Requirment, int>().GetAllAsync(spec);
            var mapped = _mapper.Map<List<RequirementDto>>(requirements);
            return Result<IReadOnlyList<RequirementDto>>.Ok(mapped);
        }
    }
}

