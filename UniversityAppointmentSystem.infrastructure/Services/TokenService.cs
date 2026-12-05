using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.infrastructure.Identity;

namespace UniversityAppointmentSystem.infrastructure.Services
{
    public class TokenService : ITokenService
    {
        private readonly JwtSettings jwtSettings;

        public TokenService(IOptions<JwtSettings> options)
        {
            jwtSettings = options.Value;
        }

        public string CreateToken(string userId, string email, IReadOnlyList<string> roles)
        {
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier,userId),
                new Claim(ClaimTypes.Email,email)
            };
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var secKey = jwtSettings.SecretKey;
            if(string.IsNullOrEmpty(secKey))
            {
                throw new InvalidOperationException("Jwt Secretkey is missing");
            }
            if(secKey.Length < 16)
            {
                throw new InvalidOperationException("Jwt Secretkey must be at least 16 characters long");
            }
            var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secKey));
            var credentials=new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings.Issuer,
                audience: jwtSettings.Audience,
                claims: claims,
                expires:DateTime.UtcNow.AddMinutes(jwtSettings.ExpirationInMinutes),
                signingCredentials: credentials
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class JwtSettings
    {
        public string SecretKey { get; set; } = default!;
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int ExpirationInMinutes { get; set; }
    }
}
