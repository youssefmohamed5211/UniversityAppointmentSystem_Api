using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Enums;

namespace UniversityAppointmentSystem.Application.DTOs.StaffDTOs
{
    public class StaffListDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string? Photo { get; set; }
        public StaffRole Position { get; set; }
        public string? OfficeNumber { get; set; }
        public string? DepartmentName { get; set; }
        public bool IsActive { get; set; }
    }
}
