using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.NotificationDTos
{
    public class NotificationQueryParamter
    {
        public int? NotificationId { get; set; }   
        public int? User_Id { get; set; }
        public string? Role { get; set; } 
        public string? Search { get; set; } = default!;
        public DateTime? time { get; set; }
    }
}
