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
    public class AnnouncementConfiguration : IEntityTypeConfiguration<Announcement>
    {
        public void Configure(EntityTypeBuilder<Announcement> builder)
        {

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Title).IsRequired().HasMaxLength(200);
            builder.Property(a => a.Content).IsRequired().HasMaxLength(4000);

            // Announcement -> Publisher (User)
            builder.HasOne(a => a.Publisher)
                   .WithMany(u => u.Announcements)
                   .HasForeignKey(a => a.PublisherId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Announcement -> Department
            builder.HasOne(a => a.Department)
                   .WithMany(d => d.Announcements)
                   .HasForeignKey(a => a.DepartmentId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Announcement -> Office (optional): deleting the office keeps the announcement
            builder.HasOne(a => a.Office)
                   .WithMany(o => o.Announcements)
                   .HasForeignKey(a => a.OfficeId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
