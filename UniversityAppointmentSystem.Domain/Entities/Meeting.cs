using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Common;
using UniversityAppointmentSystem.Domain.Entities.Enums;

namespace UniversityAppointmentSystem.Domain.Entities
{
    public class Meeting : BaseEntity<int>
    {
        public string Title { get; set; } = default!;
        public string? Description { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public MeetingStatus Status { get; set; } = MeetingStatus.Scheduled;
        public string? OnlineLink { get; set; }        // لو الاجتماع أونلاين
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // الدكتور اللي عامل الاجتماع (إجباري)
        public int StaffId { get; set; }
        public Staff Staff { get; set; } = default!;

        // مكان الاجتماع (اختياري، لو أونلاين يبقى null)
        public int? OfficeId { get; set; }
        public Office? Office { get; set; }

        // المادة (اختياري)
        public int? CourseId { get; set; }
        public Courses? Course { get; set; }

        // الواجبات اللي اتطلبت في الاجتماع
        public ICollection<Requirment> Requirements { get; set; } = new HashSet<Requirment>();
        public ICollection<MeetingAttendee> Attendees { get; set; } = new HashSet<MeetingAttendee>();
    }
}
