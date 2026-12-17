using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.FeedBackDTOs;
using UniversityAppointmentSystem.Application.Specification;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities;
using UniversityAppointmentSystem.Domain.Entities.Enums;

namespace UniversityAppointmentSystem.Application.Service
{
    public class FeedBackService : IFeedbackService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly INotificationRecipientService notificationService;
        private readonly ICurrentUserService currentUserService;

        public FeedBackService(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService, INotificationRecipientService notificationService)
        {
            this.notificationService = notificationService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            this.currentUserService = currentUserService;
        }
        public async Task<Result<bool>> CreateFeedbackAsync(CreateFeedbackDto dto)
        {
            var studentId = currentUserService.UserId;

            // 1. الدكتور موجود؟
            var staffExists = await _unitOfWork.GetRepository<Staff, int>().AnyAsync(s => s.Id == dto.StaffId);
            if (!staffExists)
                return Result<bool>.Fail(Error.NotFound("Staff.NotFound", "Staff member not found"));

            var now = DateTime.Now;
            var approved = StaffStudentAppointmentstatus.Approved;
            var hadAppointment = await _unitOfWork.GetRepository<StaffStudentAppointment, int>().AnyAsync(a =>
                a.StudentId == studentId &&
                a.StaffId == dto.StaffId &&
                a.Status == approved &&
                a.AppointmentDate < now);
            if (!hadAppointment)
                return Result<bool>.Fail(Error.Failure("You can only rate a staff member after an approved appointment with them"));

            // 3. قيّمه قبل كده؟
            var alreadyRated = await _unitOfWork.GetRepository<FeedBack, int>().AnyAsync(f =>
                f.StudentId == studentId && f.StaffId == dto.StaffId);
            if (alreadyRated)
                return Result<bool>.Fail(Error.Failure("You already rated this staff member"));

            // 4. اعمل التقييم
            var feedback = _mapper.Map<FeedBack>(dto);
            feedback.StudentId = studentId;
            feedback.CreatedAt = DateTime.UtcNow;

            _unitOfWork.GetRepository<FeedBack, int>().add(feedback);
            var rows = await _unitOfWork.SaveChangesAsync();

            if (rows <= 0)
                return Result<bool>.Fail(Error.Failure("Failed to add feedback"));

            await notificationService.SendAsync(
                new[] { dto.StaffId },
                "New Feedback",
                $"A student rated you {dto.Rating} out of 5.",
                studentId);

            return Result<bool>.Ok(true);

        }

        public async Task<Result<bool>> DeleteFeedbackAsync(int feedbackId)
        {
            var feedback = await _unitOfWork.GetRepository<FeedBack, int>().GetByIdAsync(feedbackId);
            if (feedback == null)
                return Result<bool>.Fail(Error.NotFound("Feedback.NotFound", "Feedback not found"));

            if (currentUserService.Role != "Admin" && feedback.StudentId != currentUserService.UserId)
                return Result<bool>.Fail(Error.Failure("You can only delete your own feedback"));

            _unitOfWork.GetRepository<FeedBack, int>().delete(feedback);
            var rows = await _unitOfWork.SaveChangesAsync();

            return rows > 0
                ? Result<bool>.Ok(true)
                : Result<bool>.Fail(Error.Failure("Failed to delete feedback"));
        }

        public async Task<Result<IReadOnlyList<FeedbackDto>>> GetMyFeedbacksAsync()
        {
            var userId = currentUserService.UserId;


            var spec = currentUserService.Role == "Staff"
                ? new FeedbackSpecification(userId, null)
                : new FeedbackSpecification(null, userId);

            var feedbacks = await _unitOfWork.GetRepository<FeedBack, int>().GetAllAsync(spec);
            var mapped = _mapper.Map<List<FeedbackDto>>(feedbacks);
            return Result<IReadOnlyList<FeedbackDto>>.Ok(mapped);
        }

        public async Task<Result<StaffFeedbackSummaryDto>> GetStaffFeedbacksAsync(int staffId)
        {
            var staffExists = await _unitOfWork.GetRepository<Staff, int>().AnyAsync(s => s.Id == staffId);
            if (!staffExists)
                return Result<StaffFeedbackSummaryDto>.Fail(Error.NotFound("Staff.NotFound", "Staff member not found"));

            var feedbacks = (await _unitOfWork.GetRepository<FeedBack, int>()
                                              .GetAllAsync(new FeedbackSpecification(staffId, null))).ToList();

            var summary = new StaffFeedbackSummaryDto
            {
                StaffId = staffId,
                TotalFeedbacks = feedbacks.Count,
                AverageRating = feedbacks.Count == 0 ? 0 : Math.Round(feedbacks.Average(f => f.Rating), 1),
                Feedbacks = _mapper.Map<List<FeedbackDto>>(feedbacks)
            };

            // Other users see ratings and comments without knowing who wrote them
            if (currentUserService.Role != "Admin" && currentUserService.UserId != staffId)
            {
                foreach (var item in summary.Feedbacks.Where(f => f.StudentId != currentUserService.UserId))
                {
                    item.StudentId = 0;
                    item.StudentName = "Student";
                }
            }

            return Result<StaffFeedbackSummaryDto>.Ok(summary);
        }
    }
}
