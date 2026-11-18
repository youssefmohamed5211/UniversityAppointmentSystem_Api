using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Common;

namespace UniversityAppointmentSystem.Domain.Entities
{
    public class Department : BaseEntity<int>
    {
        public string DeptName { get; set; } = default!;

        public string Code { get; set; } = default!;

        public string Description { get; set; } = default!;

        public ICollection<Courses> Courses { get; set; } = new HashSet<Courses>();

        public ICollection<Office> Offices { get; set; } = new HashSet<Office>();

        public ICollection<Announcement> Announcements { get; set; } = new HashSet<Announcement>();

    }
}
