using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.DTOs.AppointmentDTOs
{
    public class BookAppointmentDto
    {
        [Required]
        public int TimeSlotId { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }
    }
}
