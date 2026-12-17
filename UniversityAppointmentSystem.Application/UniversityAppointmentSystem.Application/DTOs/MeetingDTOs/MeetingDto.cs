using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.MeetingDTOs
{
    public class MeetingDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; } = default!;
        public string? OnlineLink { get; set; }

        public int StaffId { get; set; }
        public string StaffName { get; set; } = default!;

        public int? OfficeId { get; set; }
        public string? OfficeNumber { get; set; }

        public int? CourseId { get; set; }
        public string? CourseName { get; set; }

        public int AttendeesCount { get; set; }
        public int RequirementsCount { get; set; }
        public List<MeetingAttendeeDto> Attendees { get; set; } = new();
    }
}
