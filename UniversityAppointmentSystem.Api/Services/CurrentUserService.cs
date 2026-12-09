using System.Security.Claims;
using UniversityAppointmentSystem.Application.Contracts;

namespace UniversityAppointmentSystem.Api.Services
{
    public class CurrentUserService : ICurrentUserService
    {

        private readonly IHttpContextAccessor _httpContextAccessor;
        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int UserId
        {
            get
            {
                var id = _httpContextAccessor.HttpContext.User.FindFirstValue(claimType: ClaimTypes.NameIdentifier);
                return int.Parse(id!);
            }
        }

        public string Email
        {
            get
            {
                var email = _httpContextAccessor.HttpContext!.User.FindFirstValue(claimType: ClaimTypes.Email);
                return email;
            }
        }

        public string Role=>  _httpContextAccessor.HttpContext!.User.FindFirstValue(claimType: ClaimTypes.Role);


    }
}