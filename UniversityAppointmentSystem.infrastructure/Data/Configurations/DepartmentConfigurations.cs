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
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Departments");
            builder.HasKey(d => d.Id);

            builder.Property(d => d.DeptName).IsRequired().HasMaxLength(100);

            builder.Property(d => d.Code).IsRequired().HasMaxLength(10);
            builder.HasIndex(d => d.Code).IsUnique();

            builder.Property(d => d.Description).HasMaxLength(500);

            // Relations to Courses / Offices / Announcements are configured on the child side
        }
    }
}

