using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.IdentityDTOs
{
    public class UserDto
    {
        public int UserId { get; set; }                 // ProfileId (StudentId / StaffId / AdminId)
        public string Email { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public IReadOnlyList<string> Role { get; set; } = default!;    // Admin / Staff / Student
        public string Token { get; set; } = default!;
    }
}
