using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.OfficesDTOs
{
    public class OfficeQueryParam
    {
        public int? DepartmentId { get; set; }
        public bool? IsActive { get; set; }
        public string? Search { get; set; }
    }
}
