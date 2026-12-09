using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.TimeSlotDtos
{
    public class TimeSlotDto
    {
        public int Id { get; set; }
        public DayOfWeek Day { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int MaxCapacity { get; set; }
        public bool IsActive { get; set; }
        public int StaffId { get; set; }
        public string? StaffName { get; set; }      // from Staff (needs Include)

        public int OfficeId { get; set; }
        public string? OfficeNumber { get; set; }
    }
}
