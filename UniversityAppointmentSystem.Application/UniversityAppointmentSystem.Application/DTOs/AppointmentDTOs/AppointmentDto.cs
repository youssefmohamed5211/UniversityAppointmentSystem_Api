using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.AppointmentDTOs
{
    public class AppointmentDto
    {
        public int Id { get; set; }
        public int TimeSlotId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Status { get; set; } = default!;
        public string? Feedback { get; set; }          // ملاحظات الدكتور

        public int StudentId { get; set; }
        public string StudentName { get; set; } = default!;

        public int StaffId { get; set; }
        public string StaffName { get; set; } = default!;

        public string? OfficeNumber { get; set; }
    }
}
