using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.StudentDTOs
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}".Trim();
        public string? Photo { get; set; }
        public bool IsActive { get; set; }

        public string Nationality { get; set; } = default!;
        public decimal GPA { get; set; }
        public string AcademicLevel { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
