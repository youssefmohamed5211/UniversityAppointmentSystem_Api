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
    public class NotificationRecipientConfigurations : IEntityTypeConfiguration<NotificationRecipient>
    {
        public void Configure(EntityTypeBuilder<NotificationRecipient> builder)
        {
            builder.ToTable("NotificationRecipients");

            builder.HasOne(r => r.Receiver)
                   .WithMany(u => u.ReceivedNotifications)
                   .HasForeignKey(r => r.ReceiverId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasKey(r => r.Id);


            builder.Property(r => r.IsRead)
                   .HasDefaultValue(false);


            builder.HasIndex(r => new { r.NotificationId, r.ReceiverId })
                   .IsUnique();


            builder.HasIndex(r => new { r.ReceiverId, r.IsRead });

        }
    }
}
