using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Domain.Entities
{ 
    public class MeetingAttendee 
    {
        public int MeetingId { get; set; }
        public Meeting Meeting { get; set; } = default!;

        public int StudentId { get; set; }
        public Student Student { get; set; } = default!;
    }
}
