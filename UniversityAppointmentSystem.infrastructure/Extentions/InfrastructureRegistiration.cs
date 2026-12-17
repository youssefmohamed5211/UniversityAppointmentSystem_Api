using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.infrastructure.Data.Contexts;
using UniversityAppointmentSystem.infrastructure.DataSeeder;
using UniversityAppointmentSystem.infrastructure.Identity;
using UniversityAppointmentSystem.infrastructure.Repository;
using UniversityAppointmentSystem.infrastructure.Services;


namespace UniversityAppointmentSystem.infrastructure.Extentions
{
    public static class InfrastructureRegistiration
    {
        public static void AddInfrastructure(this IServiceCollection services,IConfiguration configuration)
        {

            services.AddDbContext<UniversityAppointmentDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped<IDataSeeder, CatalogDataSeeder>();
            services.AddScoped<IdentityDataSeeder>();               // ← ضيفه
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IIdentityService, IdentityService>();
            services.AddScoped<ITokenService, TokenService>();  
            services.AddScoped(typeof(IGenaricRepository<,>), typeof(GenaricRepository<,>));
            services.AddSingleton<IConnectionMultiplexer>(config =>
            {
                return ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis"));
            });
            services.AddScoped<ISlotReservationRepo, SlotReservationRepo>();

            services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;

                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            }).AddRoles<IdentityRole>().AddEntityFrameworkStores<UniversityAppointmentDbContext>();


            var jwtSettings = configuration.GetSection("Jwt").Get<JwtSettings>();
            services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(opt =>
            {
                opt.SaveToken = true;
                opt.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                    ClockSkew = TimeSpan.Zero
                };
            });
        }
    }
}
