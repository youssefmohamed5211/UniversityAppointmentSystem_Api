using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.TimeSlotDtos
{
    public class UpdateTimeSlotDto
    {
        [Required]
        public DayOfWeek Day { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        [Range(1, 100)]
        public int MaxCapacity { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
