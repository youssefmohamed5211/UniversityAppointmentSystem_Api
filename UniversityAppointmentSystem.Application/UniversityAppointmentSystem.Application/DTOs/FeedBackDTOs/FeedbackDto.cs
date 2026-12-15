using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.FeedBackDTOs
{
    public class FeedbackDto
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string? Comments { get; set; }
        public DateTime CreatedAt { get; set; }

        public int StudentId { get; set; }
        public string StudentName { get; set; } = default!;

        public int StaffId { get; set; }
        public string StaffName { get; set; } = default!;
    }
}
