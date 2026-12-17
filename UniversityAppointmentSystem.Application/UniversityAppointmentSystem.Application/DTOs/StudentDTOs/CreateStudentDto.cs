using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.StudentDTOs
{
    public class CreateStudentDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = default!;

        [Required, MinLength(8)]
        public string Password { get; set; } = default!;

        [Required, MaxLength(50)]
        public string FirstName { get; set; } = default!;

        [Required, MaxLength(50)]
        public string LastName { get; set; } = default!;

        [Required]
        public string Nationality { get; set; } = default!;

        [Range(typeof(decimal), "0", "4", ParseLimitsInInvariantCulture = true)]
        public decimal GPA { get; set; }

        [Required]
        public string AcademicLevel { get; set; } = default!;

        public DateTime DateOfBirth { get; set; }
    }
}
