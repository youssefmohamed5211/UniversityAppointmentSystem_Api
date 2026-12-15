using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.MeetingDTOs
{
    public class AddAttendeeDto
    {
        [Required, MinLength(1)]
        public List<int> StudentIds { get; set; } = new();
    }
}
