using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Enums;

namespace UniversityAppointmentSystem.Application.DTOs.StaffDTOs
{
    public class UpdateStaffDto
    {
        [Required, MaxLength(50)]
        public string FirstName { get; set; } = default!;

        [Required, MaxLength(50)]
        public string LastName { get; set; } = default!;

        public StaffRole Position { get; set; }

        [Required]
        public string Phone { get; set; } = default!;

        [Required]
        public string Bio { get; set; } = default!;

        [Required]
        public int OfficeId { get; set; }

        public string? Photo { get; set; }
    }
}
