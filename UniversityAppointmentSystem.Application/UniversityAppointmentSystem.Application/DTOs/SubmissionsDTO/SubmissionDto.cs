using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.SubmissionsDTO
{
    public class SubmissionDto
    {
        public int Id { get; set; }

        public int RequirementId { get; set; }
        public string RequirementTitle { get; set; } = default!;
        public DateTime DueDate { get; set; }

        public int StudentId { get; set; }
        public string StudentName { get; set; } = default!;

        public DateTime? SubmissionDate { get; set; }
        public string? FilePath { get; set; }
        public string Status { get; set; } = default!;
        public decimal? Grade { get; set; }
        public string? Feedback { get; set; }
    }
}
