using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.Common
{
    public class ApplicationUserDto
    {
        public int UserId { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public string Name { get; set; } = default!;
        public IReadOnlyList<string> Role { get; set; }= new List<string>();
        public bool IsActive { get; set; } = default!;
    }
}
