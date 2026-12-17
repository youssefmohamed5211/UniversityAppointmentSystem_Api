using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversityAppointmentSystem.Api.Services;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.IdentityDTOs;

namespace UniversityAppointmentSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly Application.Contracts.IAuthenticationService authenticationService;

        public AuthenticationController(Application.Contracts.IAuthenticationService authenticationService)
        {
            this.authenticationService = authenticationService;
        }

        [HttpPost("login")]
        public async Task<ActionResult> LoginAsync(LoginDto loginDto)
        {
            var result = await authenticationService.LoginAsync(loginDto);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        [Authorize]
        [HttpPut("password")]
        public async Task<ActionResult> ChangePasswordAsync(Application.DTOs.IdentityDTOs.ChangePasswordDto dto)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email))
                return Unauthorized();
            var result = await authenticationService.ChangePasswordAsync(email, dto.CurrentPassword, dto.NewPassword);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        [Authorize]
        [HttpGet("Me")]
        public async Task<ActionResult> GetCurrentUser()
        {
            var email=User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email))
                return Unauthorized();
            var result = await authenticationService.GetCurrentUserAsync(email);
            return result.IsSuccess ? Ok(result.data) : NotFound(result.Errors);
        }

        [Authorize]
        [HttpGet("whoami")]
        public  IActionResult whoami(ICurrentUserService currentUserService)
        {
            return Ok(new
            {
                UserId= currentUserService.UserId,
                Email=currentUserService.Email,
                Role = currentUserService.Role
            });
        }

    }
}
