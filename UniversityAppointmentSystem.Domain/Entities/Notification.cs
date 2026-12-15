using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Common;

namespace UniversityAppointmentSystem.Domain.Entities
{
    public class Notification : BaseEntity<int>
    {

        public string Title { get; set; } = default!;

        public string Message { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User? Sender { get; set; } = default!;
        public int? SenderId { get; set; }//Fk

        public ICollection<NotificationRecipient> Recipients { get; set; } = new HashSet<NotificationRecipient>();
    }
}
