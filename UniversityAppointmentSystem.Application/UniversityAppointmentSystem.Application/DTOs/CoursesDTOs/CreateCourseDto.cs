using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.CoursesDTOs
{
    public class CreateCourseDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = default!;

        [Required, MaxLength(20)]
        public string Code { get; set; } = default!;

        [Range(1, 6)]
        public int CreditHours { get; set; }

        [Required, MaxLength(20)]
        public string Level { get; set; } = default!;

        [Range(1, 1000)]
        public int MaxCapacity { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "DepartmentId is required")]
        public int DepartmentId { get; set; }

    }
}
