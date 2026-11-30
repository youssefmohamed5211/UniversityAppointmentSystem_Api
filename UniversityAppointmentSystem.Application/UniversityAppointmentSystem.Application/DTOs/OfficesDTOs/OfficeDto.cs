using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.OfficesDTOs
{
    public class OfficeDto
    {
        public int Id { get; set; }
        public string Number { get; set; } = default!;
        public string Location { get; set; } = default!;
        public int Capacity { get; set; }
        public string Description { get; set; } = default!;
        public bool IsActive { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = default!;
    }
}
