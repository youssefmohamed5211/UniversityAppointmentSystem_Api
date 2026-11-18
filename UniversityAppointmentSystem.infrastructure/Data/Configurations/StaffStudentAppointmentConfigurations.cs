using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.infrastructure.Data.Configurations
{
    public class StaffStudentAppointmentConfiguration : IEntityTypeConfiguration<StaffStudentAppointment>
    {
        public void Configure(EntityTypeBuilder<StaffStudentAppointment> builder)
        {
            builder.ToTable("Appointments");
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
            builder.Property(a => a.Feedback).HasMaxLength(1000);

            // A student can't book the same slot twice on the same date
            builder.HasIndex(a => new { a.StudentId, a.TimeSlotId, a.AppointmentDate }).IsUnique();

            // Appointment -> Student
            builder.HasOne(a => a.Student)
                   .WithMany(s => s.Appointments)
                   .HasForeignKey(a => a.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Appointment -> Staff
            builder.HasOne(a => a.Staff)
                   .WithMany(s => s.Appointments)
                   .HasForeignKey(a => a.StaffId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Appointment -> TimeSlot
            builder.HasOne(a => a.TimeSlot)
                   .WithMany(ts => ts.Appointments)
                   .HasForeignKey(a => a.TimeSlotId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
