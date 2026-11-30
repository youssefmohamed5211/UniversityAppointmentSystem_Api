using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs
{
    public class DepartmentDto
    {
        public int Id { get; set; }

        public string DeptName { get; set; } = default!;

        public string Code { get; set; } = default!;

        public string Description { get; set; } = default!;

    }
}
