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
    public class StudentSubmissionConfiguration : IEntityTypeConfiguration<StudentSubmission>
    {
        public void Configure(EntityTypeBuilder<StudentSubmission> builder)
        {
            builder.ToTable("StudentSubmissions");
            builder.HasKey(s => s.Id);

            builder.Property(s => s.FilePath).HasMaxLength(500);
            builder.Property(s => s.Feedback).HasMaxLength(1000);
            builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(20);
            builder.Property(s => s.Grade).HasPrecision(5, 2);   // e.g. 100.00

            // One submission per student per requirement
            builder.HasIndex(s => new { s.StudentId, s.RequirementId }).IsUnique();

            builder.HasOne(s => s.Student)
                   .WithMany(st => st.StudentSubmissions)
                   .HasForeignKey(s => s.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Deleting a requirement deletes its submissions
            builder.HasOne(s => s.Requirement)
                   .WithMany(r => r.studentSubmissions)
                   .HasForeignKey(s => s.RequirementId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
