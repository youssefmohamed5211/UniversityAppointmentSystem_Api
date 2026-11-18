using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Common;

namespace UniversityAppointmentSystem.Domain.Entities
{
    public class Office : BaseEntity<int>
    {
        public string Number { get; set; } = default!;
        public string Location { get; set; } = default!;
        public int Capacity { get; set; }
        public string Description { get; set; } = default!;
        public bool IsActive { get; set; } = true;


        public ICollection<Staff> StaffMembers { get; set; } = new List<Staff>();

        public Department Department { get; set; } = default!;
        public int DepartmentId { get; set; }

        public ICollection<TimeSlots> TimeSlots { get; set; } = new HashSet<TimeSlots>();


        public ICollection<Announcement> Announcements { get; set; } = new HashSet<Announcement>();

        public ICollection<Meeting> Meetings { get; set; } = new HashSet<Meeting>();

    }
}
