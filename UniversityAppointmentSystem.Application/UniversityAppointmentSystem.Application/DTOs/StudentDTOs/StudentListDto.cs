using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.StudentDTOs
{
    public class StudentListDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string AcademicLevel { get; set; } = default!;
        public decimal GPA { get; set; }
        public bool IsActive { get; set; }

    }
}
