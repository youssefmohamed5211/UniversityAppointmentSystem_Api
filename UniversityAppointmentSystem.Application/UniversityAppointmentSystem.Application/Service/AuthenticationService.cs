using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.IdentityDTOs;

namespace UniversityAppointmentSystem.Application.Service
{
    public class AuthenticationService:IAuthenticationService
    {
        private readonly ITokenService tokenService;
        private readonly IIdentityService identityService;

        public AuthenticationService(ITokenService tokenService, IIdentityService identityService)
        {
            this.tokenService = tokenService;
            this.identityService = identityService;
        }

        public async Task<Result<bool>> CheckEmailexist(string email)
        {
            var user = await identityService.GetUserByEmail(email);
            if (!user.IsSuccess)
            {
                return Result<bool>.Ok(false);
            }
            return Result<bool>.Ok(true);
        }

        public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto)
        {
            var user = await identityService.GetUserByEmail(loginDto.Email);
            if (!user.IsSuccess)
            {
                return Result<UserDto>.Fail(Error.Failure("Invalid email or Invalid Password "));
            }
            var checkpass = await identityService.CheckPasswordAsync(loginDto.Email, loginDto.Password);
            if (!checkpass.IsSuccess ||!checkpass.data)
            {
                return Result<UserDto>.Fail(Error.Failure("Invalid email or password"));
            }
            if(user.data.IsActive == false)
            {
                return Result<UserDto>.Fail(Error.Failure("User is inactive"));
            }

            var token=tokenService.CreateToken(user.data.UserId.ToString(), user.data.Email, user.data.Role);
            return Result<UserDto>.Ok(new UserDto
            {
                Email = user.data.Email,
                UserName = user.data.UserName,
                Role = user.data.Role,
                Token = token,
                UserId= user.data.UserId,
            });
        }


        public async Task<Result<UserDto>> GetCurrentUserAsync(string email)
        {
            var user=await identityService.GetUserByEmail(email);
            if(!user.IsSuccess)
            {
                return Result<UserDto>.Fail(Error.Failure("User not found"));
            }
            var roles=await identityService.GetUserRoles(email);
            var token= tokenService.CreateToken(user.data.UserId.ToString(), user.data.Email, roles.data);
            if(!user.data.IsActive)
                return Result<UserDto>.Fail(Error.Failure("User is inactive"));
            return Result<UserDto>.Ok(new UserDto
            {
                Email = user.data.Email,
                UserName = user.data.UserName,
                Role = roles.data,
                Token = token,
                UserId = user.data.UserId,
            });
        }

        public Task<Result<bool>> ChangePasswordAsync(string email, string currentPassword, string newPassword)
            => identityService.ChangePasswordAsync(email, currentPassword, newPassword);
    }
}
