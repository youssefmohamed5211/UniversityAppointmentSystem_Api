using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Enums;

namespace UniversityAppointmentSystem.Application.DTOs.StaffDTOs
{
    public class CreateStaffDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = default!;

        [Required, MinLength(6)]
        public string Password { get; set; } = default!;

        [Required, MaxLength(50)]
        public string FirstName { get; set; } = default!;

        [Required, MaxLength(50)]
        public string LastName { get; set; } = default!;

        public StaffRole Position { get; set; }

        [Required]
        public string Phone { get; set; } = default!;

        [Required]
        public string Bio { get; set; } = default!;

        public DateTime HiredDate { get; set; }

        [Required]
        public int OfficeId { get; set; }
    }
}
