using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.CoursesDTOs
{
    public class CoursesDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Code { get; set; } = default!;
        public int CreditHours { get; set; }
        public string Level { get; set; } = default!;
        public int MaxCapacity { get; set; }
        public bool IsActive { get; set; }

        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = default!;
    }
}
