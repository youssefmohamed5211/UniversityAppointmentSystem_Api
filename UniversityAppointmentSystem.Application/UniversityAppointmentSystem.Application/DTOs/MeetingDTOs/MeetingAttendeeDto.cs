using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.MeetingDTOs
{
    public class MeetingAttendeeDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = default!;
    }
}
