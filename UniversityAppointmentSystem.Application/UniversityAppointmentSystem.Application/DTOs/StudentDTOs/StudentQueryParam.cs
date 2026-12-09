using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.StudentDTOs
{
    public class StudentQueryParam
    {
        public string? Sort { get; set; }
        public bool? IsActive { get; set; }
        public string? AcademicLevel { get; set; }
        public string? Search { get; set; }
    }
}
