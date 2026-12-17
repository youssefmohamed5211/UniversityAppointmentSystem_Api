using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Common;

namespace UniversityAppointmentSystem.Application.Contracts
{
    public interface IIdentityService
    {
        Task<Result<bool>>CheckEmailExist(string email);
        Task<Result<bool>>CheckPasswordAsync(string email, string password);
        Task<Result<IReadOnlyList<string>>>GetUserRoles(string email);
        Task<Result<ApplicationUserDto>>GetUserByEmail(string email);
        Task<Result<string>> CreateUserAsync(string email, string password, string role);  // بترجّع الـ Identity Id
        Task<Result<bool>> DeleteUserAsync(string identityUserId);
        Task<Result<bool>> ChangePasswordAsync(string email, string currentPassword, string newPassword);
    }
}
