using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.SubmissionsDTO;
using UniversityAppointmentSystem.Application.Specification;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Service
{
    public class SubmissionService:ISubmissionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService currentUserService;
        private readonly INotificationRecipientService notificationService;

        public SubmissionService(IUnitOfWork unitOfWork, IMapper mapper,
                                 ICurrentUserService currentUserService,
                                 INotificationRecipientService notificationService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            this.currentUserService = currentUserService;
            this.notificationService = notificationService;
        }

        public async Task<Result<bool>> SubmitAsync(SubmitDto dto)
        {
            var studentId = currentUserService.UserId;

            var requirement = await _unitOfWork.GetRepository<Requirment, int>()
                                               .GetByIdAsync(new RequirementSpecification(dto.RequirementId));
            if (requirement == null)
                return Result<bool>.Fail(Error.NotFound("Requirement.NotFound", "Requirement not found"));


            var isAttendee = await _unitOfWork.GetRepository<MeetingAttendee, int>().AnyAsync(a =>
                a.MeetingId == requirement.MeetingId && a.StudentId == studentId);
            if (!isAttendee)
                return Result<bool>.Fail(Error.Failure("You are not part of this meeting"));


            if (requirement.DueDate < DateTime.Now)
                return Result<bool>.Fail(Error.Failure("The deadline has passed"));

            var repo = _unitOfWork.GetRepository<StudentSubmission, int>();


            var existing = (await repo.GetAllAsync(new SubmissionSpecfication(dto.RequirementId, studentId)))
                           .FirstOrDefault();

            if (existing != null)
            {
                if (existing.Grade != null)
                    return Result<bool>.Fail(Error.Failure("This submission was already graded"));

                existing.FilePath = dto.FilePath;
                existing.Status = Domain.Entities.Enums.Requirment_status.Submitted;
                existing.SubmissionDate = DateTime.Now;
                repo.udpate(existing);
            }
            else
            {
                repo.add(new StudentSubmission
                {
                    StudentId = studentId,
                    RequirementId = dto.RequirementId,
                    FilePath = dto.FilePath,
                    Status = Domain.Entities.Enums.Requirment_status.Submitted,
                    SubmissionDate = DateTime.Now
                });
            }

            var rows = await _unitOfWork.SaveChangesAsync();
            if (rows <= 0)
                return Result<bool>.Fail(Error.Failure("Failed to submit"));

  
            await notificationService.SendAsync(
                new[] { requirement.Meeting.StaffId },
                $"New Submission: {requirement.Title}",
                $"A student submitted '{requirement.Title}'.",
                studentId);

            return Result<bool>.Ok(true);
        }

       
        public async Task<Result<IReadOnlyList<SubmissionDto>>> GetMySubmissionsAsync()
        {
            var submissions = await _unitOfWork.GetRepository<StudentSubmission, int>()
                                               .GetAllAsync(new SubmissionSpecfication(null, currentUserService.UserId));

            var mapped = _mapper.Map<List<SubmissionDto>>(submissions);
            return Result<IReadOnlyList<SubmissionDto>>.Ok(mapped);
        }

   
        public async Task<Result<IReadOnlyList<SubmissionDto>>> GetSubmissionsByRequirementAsync(int requirementId)
        {
            var requirement = await _unitOfWork.GetRepository<Requirment, int>()
                                               .GetByIdAsync(new RequirementSpecification(requirementId));
            if (requirement == null)
                return Result<IReadOnlyList<SubmissionDto>>.Fail(Error.NotFound("Requirement.NotFound", "Requirement not found"));

            if (currentUserService.Role != "Admin" && requirement.Meeting.StaffId != currentUserService.UserId)
                return Result<IReadOnlyList<SubmissionDto>>.Fail(Error.Failure("You can only view submissions of your own requirements"));

            var submissions = await _unitOfWork.GetRepository<StudentSubmission, int>()
                                               .GetAllAsync(new SubmissionSpecfication(requirementId, null));

            var mapped = _mapper.Map<List<SubmissionDto>>(submissions);
            return Result<IReadOnlyList<SubmissionDto>>.Ok(mapped);
        }


        public async Task<Result<bool>> GradeSubmissionAsync(int submissionId, GradeSubmissionDto dto)
        {
            var submission = await _unitOfWork.GetRepository<StudentSubmission, int>()
                                              .GetByIdAsync(new SubmissionSpecfication(submissionId));
            if (submission == null)
                return Result<bool>.Fail(Error.NotFound("Submission.NotFound", "Submission not found"));

            if (currentUserService.Role != "Admin" && submission.Requirement.Meeting.StaffId != currentUserService.UserId)
                return Result<bool>.Fail(Error.Failure("You can only grade submissions of your own requirements"));

            if (submission.SubmissionDate == null)
                return Result<bool>.Fail(Error.Failure("The student has not submitted yet"));

            submission.Grade = dto.Grade;
            submission.Feedback = dto.Feedback;
            submission.Status = dto.Status;

            _unitOfWork.GetRepository<StudentSubmission, int>().udpate(submission);
            var rows = await _unitOfWork.SaveChangesAsync();
            if (rows <= 0)
                return Result<bool>.Fail(Error.Failure("Failed to grade submission"));

  
            await notificationService.SendAsync(
                new[] { submission.StudentId },
                "Submission Graded",
                $"Your '{submission.Requirement.Title}' submission was graded: {dto.Grade}.",
                currentUserService.UserId);

            return Result<bool>.Ok(true);
        }
    }
}
