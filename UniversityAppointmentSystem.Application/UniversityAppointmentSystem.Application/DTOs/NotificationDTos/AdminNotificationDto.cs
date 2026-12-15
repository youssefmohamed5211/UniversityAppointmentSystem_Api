using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.NotificationDTos
{
    public class AdminNotificationDto
    {
            public int NotificationId { get; set; }
            public string Title { get; set; } = default!;
            public string Message { get; set; } = default!;
            public DateTime CreatedAt { get; set; }

            public string SenderName { get; set; } = default!;
            public int ReceiverId { get; set; }
            public string ReceiverName { get; set; } = default!;
            public string ReceiverRole { get; set; } = default!;

            public bool IsRead { get; set; }
            public DateTime? ReadAt { get; set; }
        }
    }