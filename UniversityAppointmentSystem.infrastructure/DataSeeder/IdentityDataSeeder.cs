using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UniversityAppointmentSystem.Domain.Entities;
using UniversityAppointmentSystem.infrastructure.Data.Contexts;
using UniversityAppointmentSystem.infrastructure.Identity;

namespace UniversityAppointmentSystem.infrastructure.DataSeeder
{
    public class IdentityDataSeeder
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly UniversityAppointmentDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public IdentityDataSeeder(UniversityAppointmentDbContext dbContext,
                                  UserManager<ApplicationUser> userManager,
                                  RoleManager<IdentityRole> roleManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task SeedAsync(string seedRoot)
        {
            await SeedRolesAsync("Admin", "Staff", "Student");

            await SeedUsersIfEmpty<Adminstrator>(seedRoot, "administrators.json", "Admin");
            await SeedUsersIfEmpty<Staff>(seedRoot, "staff.json", "Staff");
            await SeedUsersIfEmpty<Student>(seedRoot, "students.json", "Student");
        }

        private async Task SeedRolesAsync(params string[] roles)
        {
            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                    await _roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        private async Task SeedUsersIfEmpty<T>(string rootPath, string fileName, string role) where T : User
        {
            if (await _dbContext.Set<T>().AnyAsync())
                return;

            var filePath = Path.Combine(rootPath, fileName);
            if (!File.Exists(filePath))
                return;

            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            var elements = await JsonSerializer.DeserializeAsync<List<JsonElement>>(stream, JsonOptions);
            if (elements is null || elements.Count == 0)
                return;

            var profiles = new List<T>();

            foreach (var element in elements)
            {
                if (!element.TryGetProperty("Email", out var emailProp))
                    throw new InvalidOperationException($"{fileName}: every item must have an Email");
                var email = emailProp.GetString()!;

                // 1. Identity account (login)
                var account = await _userManager.FindByEmailAsync(email);
                if (account is null)
                {
                    account = new ApplicationUser
                    {
                        UserName = email,
                        Email = email,
                        EmailConfirmed = true
                    };

                    var result = await _userManager.CreateAsync(account, "P@ssw0rd!");
                    if (!result.Succeeded)
                        throw new InvalidOperationException(
                            $"Failed to create {email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }

                if (!await _userManager.IsInRoleAsync(account, role))
                    await _userManager.AddToRoleAsync(account, role);

                // 2. Profile (Admin / Staff / Student) linked to the account
                var profile = element.Deserialize<T>(JsonOptions)!;
                profile.IdentityUserId = account.Id;
                profiles.Add(profile);
            }

            // 3. Save all profiles ONCE, after the loop
            await _dbContext.InsertWithIdentityAsync(profiles);
        }
    }
}