using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Common;

namespace UniversityAppointmentSystem.Domain.Entities
{
    public abstract class User : BaseEntity<int>
    {
        public string IdentityUserId { get; set; } = default!;   

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Photo { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Notification> SentNotifications { get; set; } = new List<Notification>();
        public ICollection<Announcement> Announcements { get; set; } = new List<Announcement>();
        public ICollection<NotificationRecipient> ReceivedNotifications { get; set; } = new List<NotificationRecipient>();
    }
}
