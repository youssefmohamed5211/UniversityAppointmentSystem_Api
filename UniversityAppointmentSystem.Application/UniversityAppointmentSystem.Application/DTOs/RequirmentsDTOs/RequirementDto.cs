using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.RequirmentsDTOs
{
    public class RequirementDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public DateTime DueDate { get; set; }
        public bool IsOverdue => DueDate < DateTime.Now;   // معاده عدّى؟

        public int MeetingId { get; set; }
        public string MeetingTitle { get; set; } = default!;
    }
}
