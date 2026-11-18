using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Common;
using UniversityAppointmentSystem.Domain.Entities.Enums;

namespace UniversityAppointmentSystem.Domain.Entities
{
    public class StaffStudentAppointment : BaseEntity<int>
    {
        public DateTime AppointmentDate { get; set; }
        public StaffStudentAppointmentstatus Status { get; set; } = StaffStudentAppointmentstatus.Pending;   // Pending, Approved, Cancelled

        public string? Feedback { get; set; }

        // Foreign Key للطالب
        public Student Student { get; set; } = default!;
        public int StudentId { get; set; }

        // Foreign Key للدكتور/الموظف
        public Staff Staff { get; set; } = default!;
        public int StaffId { get; set; }

        // لو الميعاد مرتبط بفترة زمنية معينة (TimeSlot)
        public TimeSlots TimeSlot { get; set; } = default!;
        public int TimeSlotId { get; set; }
    }
}
