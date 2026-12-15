using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities;
using UniversityAppointmentSystem.Domain.Entities.Common;
using UniversityAppointmentSystem.infrastructure.Data.Contexts;

namespace UniversityAppointmentSystem.infrastructure.DataSeeder
{
    public class CatalogDataSeeder : IDataSeeder
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly UniversityAppointmentDbContext _dbContext;
        private readonly IdentityDataSeeder _identitySeeder;

        public CatalogDataSeeder(UniversityAppointmentDbContext dbContext, IdentityDataSeeder identitySeeder)
        {
            _dbContext = dbContext;
            _identitySeeder = identitySeeder;
        }

        public async Task SeedDataAsync()
        {
            if ((await _dbContext.Database.GetPendingMigrationsAsync()).Any())
                await _dbContext.Database.MigrateAsync();

            var seedRoot = Path.Combine(AppContext.BaseDirectory, "SeedData");

            // 1. من غير users
            await SeedIfEmpty<Department, int>(seedRoot, "departments.json");
            await SeedIfEmpty<Office, int>(seedRoot, "offices.json");

            // 2. Identity: Roles + Admin/Staff/Students
            await _identitySeeder.SeedAsync(seedRoot);

            await SeedIfEmpty<Courses, int>(seedRoot, "courses.json");
            await SeedIfEmpty<TimeSlots, int>(seedRoot, "timeslots.json");
            await SeedIfEmpty<Meeting, int>(seedRoot, "meetings.json");
            await SeedIfEmpty<StaffStudentAppointment, int>(seedRoot, "appointments.json");
            await SeedIfEmpty<Requirment, int>(seedRoot, "requirements.json");
            await SeedIfEmpty<StudentSubmission, int>(seedRoot, "submissions.json");
            await SeedIfEmpty<MeetingAttendee, int>(seedRoot, "meetingAttendees.json");
            await SeedIfEmpty<FeedBack, int>(seedRoot, "feedbacks.json");
            await SeedIfEmpty<Announcement, int>(seedRoot, "announcements.json");
            await SeedIfEmpty<Notification, int>(seedRoot, "notifications.json");
            await SeedIfEmpty<NotificationRecipient, int>(seedRoot, "notificationRecipients.json");
        }

        private async Task SeedIfEmpty<T, TKey>(string rootPath, string fileName) where T : BaseEntity<TKey>
        {
            if (await _dbContext.Set<T>().AnyAsync())
                return;

            // No seed file for this table: leave it empty
            var filePath = Path.Combine(rootPath, fileName);
            if (!File.Exists(filePath))
                return;

            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            var items = await JsonSerializer.DeserializeAsync<List<T>>(stream, JsonOptions);
            if (items is null || items.Count == 0)
                return;

            await _dbContext.InsertWithIdentityAsync(items);
        }
    }
}