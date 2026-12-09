using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Enums;

namespace UniversityAppointmentSystem.Application.DTOs.StaffDTOs
{
    public class StaffQueryParam
    {
        public int? DepartmentId { get; set; }   
        public int? OfficeId { get; set; }
        public StaffRole? Position { get; set; }
        public bool? IsActive { get; set; }
        public string? Search { get; set; }
        public string? Sort { get; set; }

    }
}
