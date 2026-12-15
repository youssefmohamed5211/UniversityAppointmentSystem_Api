using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.FeedBackDTOs
{
    public class StaffFeedbackSummaryDto
    {
        public int StaffId { get; set; }
        public double AverageRating { get; set; }
        public int TotalFeedbacks { get; set; }
        public List<FeedbackDto> Feedbacks { get; set; } = new();
    }
}
