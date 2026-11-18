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
    public class CoursesConfiguration : IEntityTypeConfiguration<Courses>
    {
        public void Configure(EntityTypeBuilder<Courses> builder)
        {
            builder.ToTable("Courses", t =>
            {
                t.HasCheckConstraint("CK_Courses_CreditHours", "[CreditHours] > 0");
                t.HasCheckConstraint("CK_Courses_MaxCapacity", "[MaxCapacity] > 0");
            });

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name).IsRequired().HasMaxLength(150);

            builder.Property(c => c.Code).IsRequired().HasMaxLength(20);
            builder.HasIndex(c => c.Code).IsUnique();

            builder.Property(c => c.Level).IsRequired().HasMaxLength(30);

            // Clean column names in the DB even though the C# names use underscores
            builder.Property(c => c.Credit_hours).HasColumnName("CreditHours");
            builder.Property(c => c.Max_Capacity).HasColumnName("MaxCapacity");
            builder.Property(c => c.Is_Active).HasColumnName("IsActive");

            // Course -> Department
            builder.HasOne(c => c.Department)
                   .WithMany(d => d.Courses)
                   .HasForeignKey(c => c.DepartmentId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
