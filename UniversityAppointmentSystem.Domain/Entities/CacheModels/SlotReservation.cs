using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Domain.Entities.CacheModels
{
    public class SlotReservation
    {
        public int TimeSlotId { get; set; }
        public int StudentId { get; set; }
        public DateTime ReservedAt { get; set; } = DateTime.Now;
    }
}
