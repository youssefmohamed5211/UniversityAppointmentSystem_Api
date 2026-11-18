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
    public class TimeSlotsConfiguration : IEntityTypeConfiguration<TimeSlots>
    {
        public void Configure(EntityTypeBuilder<TimeSlots> builder)
        {
            builder.ToTable("TimeSlots", t =>
            {
                t.HasCheckConstraint("CK_TimeSlots_Time", "[EndTime] > [StartTime]");
                t.HasCheckConstraint("CK_TimeSlots_MaxCapacity", "[MaxCapacity] > 0");
            });

            builder.HasKey(ts => ts.Id);

            builder.Property(ts => ts.Day).HasConversion<string>().HasMaxLength(10);

            // The same staff member can't have two slots starting at the same time on the same day
            builder.HasIndex(ts => new { ts.StaffId, ts.Day, ts.StartTime }).IsUnique();

            // TimeSlot -> Office
            builder.HasOne(ts => ts.Office)
                   .WithMany(o => o.TimeSlots)
                   .HasForeignKey(ts => ts.OfficeId)
                   .OnDelete(DeleteBehavior.Restrict);

            // TimeSlot -> Staff
            builder.HasOne(ts => ts.Staff)
                   .WithMany(s => s.TimeSlots)
                   .HasForeignKey(ts => ts.StaffId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
