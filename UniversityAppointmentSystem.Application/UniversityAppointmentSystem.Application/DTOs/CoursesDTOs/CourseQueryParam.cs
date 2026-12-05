using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.CoursesDTOs
{
    public class CourseQueryParam
    {
        public int? DepartmentId { get; set; }
        public string? search { get; set; }
        public bool? IsActive { get; set; }
        public string? Level { get; set; }
    }
}
