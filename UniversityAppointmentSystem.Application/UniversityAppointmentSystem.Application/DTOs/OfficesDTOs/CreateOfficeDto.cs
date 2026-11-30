using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.OfficesDTOs
{
    public class CreateOfficeDto
    {
        [Required, MaxLength(20)]
        public string Number { get; set; } = default!;

        [Required, MaxLength(100)]
        public string Location { get; set; } = default!;

        [Range(1, 500)]
        public int Capacity { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "DepartmentId is required")]
        public int DepartmentId { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
