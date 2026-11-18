using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Common;

namespace UniversityAppointmentSystem.Domain.Entities
{
    public class Courses : BaseEntity<int>
    {
        public string Name { get; set; } = default!;
        public string Code { get; set; } = default!;
        public int Credit_hours { get; set; }
        public string Level { get; set; } = default!;
        public int Max_Capacity { get; set; }
        public bool Is_Active { get; set; } = true;



        public Department Department { get; set; } = default!;
        public int DepartmentId { get; set; }

        public ICollection<Meeting> Meetings { get; set; } = new HashSet<Meeting>();
    }
}
