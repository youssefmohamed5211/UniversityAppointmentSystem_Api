using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs
{
    public class CreateDepartmentDto
    {
        [Required]
        [MaxLength(100)]
        public string DeptName { get; set; } = default!;

        [Required]
        [MaxLength(10)]
        public string Code { get; set; } = default!;

        [MaxLength(500)]
        public string? Description { get; set; }
    }
}
