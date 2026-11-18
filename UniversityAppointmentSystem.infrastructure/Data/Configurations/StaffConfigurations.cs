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
    public class StaffConfiguration : IEntityTypeConfiguration<Staff>
    {
        public void Configure(EntityTypeBuilder<Staff> builder)
        {
            builder.Property(s => s.Role).HasConversion<string>().HasMaxLength(30);
            builder.Property(s => s.Phone).IsRequired().HasMaxLength(20);
            builder.Property(s => s.Bio).HasMaxLength(1000);

            // Staff -> Office (many staff in one office)
            builder.HasOne(s => s.Office)
                   .WithMany(o => o.StaffMembers)
                   .HasForeignKey(s => s.OfficeId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
