using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities;
using UniversityAppointmentSystem.Domain.Entities.Common;
using UniversityAppointmentSystem.infrastructure.Data.Contexts;

namespace UniversityAppointmentSystem.infrastructure.DataSeeder
{
    public class CatalogDataSeeder : IDataSeeder
    {
        private readonly UniversityAppointmentDbContext _dbContext;

        public CatalogDataSeeder(UniversityAppointmentDbContext dbContext)
        {
            _dbContext = dbContext;
        }



        public async Task SeedDataAsync()
        {
            var pendingmigrations = _dbContext.Database.GetPendingMigrations();
            if (pendingmigrations.Any())
            {
                await _dbContext.Database.GetAppliedMigrationsAsync();
            }
            var seedRoot=Path.Combine(AppContext.BaseDirectory, "SeedData");

            
            await SeedIfEmpty<Department, int>(seedRoot, "departments.json");
            await SeedIfEmpty<Office,int>(seedRoot, "offices.json");
            await SeedIfEmpty<Student,int>(seedRoot, "students.json");
            await SeedIfEmpty<Staff, int>(seedRoot, "staff.json");
            await SeedIfEmpty<Courses, int>(seedRoot, "courses.json");
            await SeedIfEmpty<Meeting, int>(seedRoot, "meetings.json");
            await SeedIfEmpty<TimeSlots, int>(seedRoot, "timeslots.json");
            await SeedIfEmpty<StaffStudentAppointment, int>(seedRoot, "appointments.json");
            await SeedIfEmpty<Adminstrator, int>(seedRoot, "administrators.json");
            await SeedIfEmpty<Requirment, int>(seedRoot, "requirements.json");
            await SeedIfEmpty<StudentSubmission, int>(seedRoot, "submissions.json");
            await SeedIfEmpty<MeetingAttendee,int>(seedRoot, "meetingAttendees.json");
            await SeedIfEmpty<FeedBack, int>(seedRoot, "feedbacks.json");
            await SeedIfEmpty<Announcement, int>(seedRoot, "announcements.json");
            await SeedIfEmpty<Notification, int>(seedRoot, "notifications.json");


        }


        private async Task SeedIfEmpty<T, TKey>(string RootPath, string fileName) where T:BaseEntity<TKey>
        {
            if (await _dbContext.Set<T>().AnyAsync())
            {
                return;
            }
            var filepath = Path.Combine(RootPath, fileName);
            // No seed file for this table: leave it empty instead of stopping the app
            if (!File.Exists(filepath))
            {
                return;
            }
            using var stream = new FileStream(filepath, FileMode.Open, FileAccess.Read);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };
            var items = await JsonSerializer.DeserializeAsync<List<T>>(stream,options);
            var table = _dbContext.Model.FindEntityType(typeof(T))!.GetTableName();
            if (items is not null && items.Any())
            {
                try
                {
                    await _dbContext.Database.OpenConnectionAsync();
                    await _dbContext.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT [{table}] ON");
                    _dbContext.Set<T>().AddRange(items);
                    await _dbContext.SaveChangesAsync();
                    await _dbContext.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT [{table}] OFF");
                }
                finally
                {
                    await _dbContext.Database.CloseConnectionAsync();
                }

            }
        }


        }
    }
