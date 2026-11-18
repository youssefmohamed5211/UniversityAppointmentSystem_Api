using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Common;

namespace UniversityAppointmentSystem.Domain.Entities
{
    public class TimeSlots: BaseEntity<int>
    {
        public DayOfWeek Day { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public bool IsActive { get; set; } = true;

        public int MaxCapacity { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;



        // الـ Navigation Property
        public Office Office { get; set; } = default!;
        public int OfficeId { get; set; }


        public ICollection<StaffStudentAppointment> Appointments { get; set; } = new HashSet<StaffStudentAppointment>();

        public Staff Staff { get; set; } = default!;
        public int StaffId { get; set; }
    }
}
