using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.DTOs.IdentityDTOs;

namespace UniversityAppointmentSystem.Application.Contracts
{
    public interface IAuthenticationService
    {
        Task<Result<UserDto>> GetCurrentUserAsync(string email);
        Task<Result<UserDto>> LoginAsync(LoginDto loginDto);
        Task<Result<bool>>CheckEmailexist(string email);
        Task<Result<bool>> ChangePasswordAsync(string email, string currentPassword, string newPassword);    
    }
}
