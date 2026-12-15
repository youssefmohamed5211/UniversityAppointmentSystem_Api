using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.AppointmentDTOs
{
    public class AvailableSlotDto
    {
        public int TimeSlotId { get; set; }
        public DayOfWeek Day { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string? OfficeNumber { get; set; }
        public int MaxCapacity { get; set; }
        public int BookedCount { get; set; }
        public int RemainingSeats { get; set; }
    }
}
