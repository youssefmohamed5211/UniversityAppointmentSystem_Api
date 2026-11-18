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
    public class FeedBackConfiguration : IEntityTypeConfiguration<FeedBack>
    {
        public void Configure(EntityTypeBuilder<FeedBack> builder)
        {
            builder.ToTable("Feedbacks", t =>
                t.HasCheckConstraint("CK_Feedbacks_Rating", "[Rating] BETWEEN 1 AND 5"));

            builder.HasKey(f => f.Id);

            builder.Property(f => f.Comments).HasMaxLength(1000);

            // FeedBack -> Student
            builder.HasOne(f => f.Student)
                   .WithMany(s => s.Feedbacks)
                   .HasForeignKey(f => f.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);

            // FeedBack -> Staff
            builder.HasOne(f => f.Staff)
                   .WithMany(s => s.Feedbacks)
                   .HasForeignKey(f => f.StaffId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
