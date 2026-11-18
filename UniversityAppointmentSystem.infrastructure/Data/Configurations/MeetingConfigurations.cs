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
    public class MeetingConfiguration : IEntityTypeConfiguration<Meeting>
    {
        public void Configure(EntityTypeBuilder<Meeting> builder)
        {
            builder.ToTable("Meetings", t =>
                t.HasCheckConstraint("CK_Meetings_Time", "[EndTime] > [StartTime]"));

            builder.HasKey(m => m.Id);

            builder.Property(m => m.Title).IsRequired().HasMaxLength(200);
            builder.Property(m => m.Description).HasMaxLength(1000);
            builder.Property(m => m.OnlineLink).HasMaxLength(500);
            builder.Property(m => m.Status).HasConversion<string>().HasMaxLength(20);

            builder.HasIndex(m => new { m.StaffId, m.StartTime });

            // Meeting -> Staff (organizer)
            builder.HasOne(m => m.Staff)
                   .WithMany(s => s.Meetings)
                   .HasForeignKey(m => m.StaffId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Meeting -> Office (optional): deleting the office keeps the meeting
            builder.HasOne(m => m.Office)
                   .WithMany(o => o.Meetings)
                   .HasForeignKey(m => m.OfficeId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);

            // Meeting -> Course (optional)
            builder.HasOne(m => m.Course)
                   .WithMany(c => c.Meetings)
                   .HasForeignKey(m => m.CourseId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
