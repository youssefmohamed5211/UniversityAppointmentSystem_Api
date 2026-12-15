using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Common;

namespace UniversityAppointmentSystem.Domain.Entities
{
    public class NotificationRecipient:BaseEntity<int>
    {
            public int NotificationId { get; set; }
            public Notification Notification { get; set; } = default!;

            public int ReceiverId { get; set; }
            public User Receiver { get; set; } = default!;

            public bool IsRead { get; set; } = false;
            public DateTime? ReadAt { get; set; }
        }
    }
