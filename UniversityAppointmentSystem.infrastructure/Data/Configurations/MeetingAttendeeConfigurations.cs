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
    public class MeetingAttendeeConfigurations : IEntityTypeConfiguration<MeetingAttendee>
    {
        public void Configure(EntityTypeBuilder<MeetingAttendee> builder)
        {
            builder.HasIndex(x => new { x.MeetingId, x.StudentId })
            .IsUnique();
            builder.HasOne(x => x.Meeting)
               .WithMany(m => m.Attendees)
               .HasForeignKey(x => x.MeetingId)
               .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Student)
                   .WithMany(s => s.MeetingAttendances)
                   .HasForeignKey(x => x.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
