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
    public class RequirmentConfiguration : IEntityTypeConfiguration<Requirment>
    {
        public void Configure(EntityTypeBuilder<Requirment> builder)
        {
            builder.ToTable("Requirements");
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Title).IsRequired().HasMaxLength(200);
            builder.Property(r => r.Description).IsRequired().HasMaxLength(2000);

            // Deleting a meeting deletes its requirements
            builder.HasOne(r => r.Meeting)
                   .WithMany(m => m.Requirements)
                   .HasForeignKey(r => r.MeetingId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
     }
}
