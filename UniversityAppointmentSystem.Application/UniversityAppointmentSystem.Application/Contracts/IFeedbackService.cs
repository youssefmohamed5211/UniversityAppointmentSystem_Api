using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.DTOs.FeedBackDTOs;

namespace UniversityAppointmentSystem.Application.Contracts
{
    public interface IFeedbackService
    {

        Task<Result<bool>> CreateFeedbackAsync(CreateFeedbackDto dto);

        // أي حد: تقييمات دكتور معين + المتوسط
        Task<Result<StaffFeedbackSummaryDto>> GetStaffFeedbacksAsync(int staffId);

        // الطالب: اللي قيّمه / الدكتور: اللي اتقيّم بيه
        Task<Result<IReadOnlyList<FeedbackDto>>> GetMyFeedbacksAsync();

        // صاحب التقييم أو الأدمن
        Task<Result<bool>> DeleteFeedbackAsync(int feedbackId);
    }
}
