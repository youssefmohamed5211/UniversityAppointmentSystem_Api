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
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.Property(s => s.Nationality).IsRequired().HasMaxLength(50);
            builder.Property(s => s.AcademicLevel).IsRequired().HasMaxLength(30);
            builder.Property(s => s.GPA).HasPrecision(3, 2);  
        }
    }
}
