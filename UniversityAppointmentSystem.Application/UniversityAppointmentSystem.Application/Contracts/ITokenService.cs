using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Common;

namespace UniversityAppointmentSystem.Application.Contracts
{
    public interface ITokenService
    {
        string CreateToken(string userId, string email, IReadOnlyList<string> roles);
    }
}
