using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Common;

namespace UniversityAppointmentSystem.Domain.Entities
{ 
    public class MeetingAttendee :BaseEntity<int>
    {
        public int MeetingId { get; set; }
        public Meeting Meeting { get; set; } = default!;

        public int StudentId { get; set; }
        public Student Student { get; set; } = default!;
    }
}
