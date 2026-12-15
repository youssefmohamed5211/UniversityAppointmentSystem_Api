using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.NotificationDTos
{
    public class Createnotificationdto
    {
        public string Title { get; set; } = default!;
        public string Message { get; set; } = default!;
        public List<int> RecipientIds { get; set; } = [];
    }
}
