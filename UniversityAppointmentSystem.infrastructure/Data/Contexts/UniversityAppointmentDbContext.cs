using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UniversityAppointmentSystem.Domain.Entities;
using UniversityAppointmentSystem.infrastructure.Identity;

namespace UniversityAppointmentSystem.infrastructure.Data.Contexts
{
    public class UniversityAppointmentDbContext:IdentityDbContext<ApplicationUser>
    {
        public UniversityAppointmentDbContext(DbContextOptions<UniversityAppointmentDbContext> options): base(options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<User> UserProfiles { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Staff> Staff { get; set; }
        public DbSet<Adminstrator> Administrators { get; set; }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Courses> Courses { get; set; }
        public DbSet<Office> Offices { get; set; }
        public DbSet<TimeSlots> TimeSlots { get; set; }

        public DbSet<StaffStudentAppointment> Appointments { get; set; }
        public DbSet<FeedBack> Feedbacks { get; set; }

        public DbSet<Meeting> Meetings { get; set; }
        public DbSet<MeetingAttendee> MeetingAttendees { get; set; }
        public DbSet<Requirment> Requirements { get; set; }
        public DbSet<StudentSubmission> StudentSubmissions { get; set; }

        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<Notification> Notifications { get; set; }
    }
}
