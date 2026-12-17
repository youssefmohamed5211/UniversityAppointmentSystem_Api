using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Domain.Entities;
using UniversityAppointmentSystem.infrastructure.Data.Contexts;
using UniversityAppointmentSystem.infrastructure.Identity;

namespace UniversityAppointmentSystem.infrastructure.Services
{
    public class IdentityService : IIdentityService
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly UniversityAppointmentDbContext _dbContext;


        public IdentityService(UserManager<ApplicationUser> userManager, UniversityAppointmentDbContext dbContext)
        {
            _userManager = userManager;
            _dbContext = dbContext;
        }

        public async Task<Result<bool>> CheckEmailExist(string email)
        {
            var Result = await _userManager.FindByEmailAsync(email);
            if (Result == null)
                return Result<bool>.Fail(Error.Failure("Email is not found"));
            return Result<bool>.Ok(true);
        }

        public async Task<Result<bool>> CheckPasswordAsync(string email, string password)
        {
            var user =await _userManager.FindByEmailAsync(email);
            if (user == null)
                return Result<bool>.Fail(Error.Failure("Email Is Not Found "));
            if (await _userManager.IsLockedOutAsync(user))
                return Result<bool>.Fail(Error.Failure("Too many wrong passwords. Try again in 15 minutes."));

            var chekpass = await _userManager.CheckPasswordAsync(user, password);
            if (chekpass)
                await _userManager.ResetAccessFailedCountAsync(user);
            else
                await _userManager.AccessFailedAsync(user);
            if (!chekpass)
                return Result<bool>.Fail(Error.Failure("Password is not correct"));
            return Result<bool>.Ok(true);
        }

        public async Task<Result<string>> CreateUserAsync(string email, string password, string role)
        {
            var user = new ApplicationUser
            {
                Email = email,
                UserName=email.Trim(),
                EmailConfirmed = true
            };
            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                return Result<string>.Fail(Error.Failure("Failed to create user"));

            var roleResult = await _userManager.AddToRoleAsync(user, role);
            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return Result<string>.Fail(Error.Failure("Failed to assign role to user"));
            }

            return Result<string>.Ok(user.Id);
        }

        public async Task<Result<bool>> DeleteUserAsync(string identityUserId)
        {
            var user = await _userManager.FindByIdAsync(identityUserId);
            if (user is null)
                return Result<bool>.Ok(false);

            var result = await _userManager.DeleteAsync(user);
            return Result<bool>.Ok(result.Succeeded);
        }

        public async Task<Result<ApplicationUserDto>> GetUserByEmail(string email)
        {
            var user = await _userManager.FindByEmailAsync(email.Trim());
            if (user is null)
                return Result<ApplicationUserDto>.Fail(Error.Failure("User not found"));

            var profile = await _dbContext.Set<User>()
                .FirstOrDefaultAsync(u => u.IdentityUserId == user.Id);
            if (profile is null)
                return Result<ApplicationUserDto>.Fail(Error.Failure("Profile not found"));

            var roles = await _userManager.GetRolesAsync(user);

            return Result<ApplicationUserDto>.Ok(new ApplicationUserDto
            {
                UserId = profile.Id,                                      
                Email = user.Email!,
                UserName = user.UserName!,
                Name = $"{profile.FirstName} {profile.LastName}".Trim(),
                Role = roles.ToList(),
                IsActive = profile.IsActive
            });
        }

        public async Task<Result<IReadOnlyList<string>>> GetUserRoles(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return Result<IReadOnlyList<string>>.Fail(Error.Failure("Email Is Not Found "));
            var roles = await _userManager.GetRolesAsync(user);
            return Result<IReadOnlyList<string>>.Ok(roles.ToList());
        }

        public async Task<Result<bool>> ChangePasswordAsync(string email, string currentPassword, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return Result<bool>.Fail(Error.Failure("User not found"));

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
            return result.Succeeded
                ? Result<bool>.Ok(true)
                : Result<bool>.Fail(Error.Failure(string.Join(" ", result.Errors.Select(e => e.Description))));
        }
    }
}
