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
    public class OfficeConfiguration : IEntityTypeConfiguration<Office>
    {
        public void Configure(EntityTypeBuilder<Office> builder)
        {
            builder.ToTable("Offices", t =>
                t.HasCheckConstraint("CK_Offices_Capacity", "[Capacity] > 0"));

            builder.HasKey(o => o.Id);

            builder.Property(o => o.Number).IsRequired().HasMaxLength(20);
            builder.HasIndex(o => o.Number).IsUnique();

            builder.Property(o => o.Location).IsRequired().HasMaxLength(200);
            builder.Property(o => o.Description).HasMaxLength(500);

            // Office -> Department
            builder.HasOne(o => o.Department)
                   .WithMany(d => d.Offices)
                   .HasForeignKey(o => o.DepartmentId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
