using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Enums;

namespace UniversityAppointmentSystem.Domain.Entities
{
    public class Staff : User
    {
        public StaffRole Role { get; set; }
        public string Phone { get; set; } = default!;
        public string Bio { get; set; } = default!;
        public DateTime HiredDate { get; set; } = DateTime.UtcNow;
        public ICollection<Meeting> Meetings { get; set; } = new HashSet<Meeting>();


        public int OfficeId { get; set; }
        public Office Office { get; set; } = default!;

        public ICollection<StaffStudentAppointment> Appointments { get; set; } = new HashSet<StaffStudentAppointment>();
        public ICollection<TimeSlots> TimeSlots { get; set; } = new HashSet<TimeSlots>();

        public ICollection<FeedBack> Feedbacks { get; set; } = new HashSet<FeedBack>();
    }
}
