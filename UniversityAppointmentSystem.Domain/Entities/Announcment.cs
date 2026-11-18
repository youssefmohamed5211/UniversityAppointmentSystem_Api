using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Common;

namespace UniversityAppointmentSystem.Domain.Entities
{
    public class Announcement : BaseEntity<int>
    {
        public string Title { get; set; } = default!;

        public string Content { get; set; } = default!;

        public DateTime? PublishedAt { get; set; }
        public DateTime? ExpiredAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;


        public User Publisher { get; set; }
        public int PublisherId { get; set; }

        public Department Department { get; set; } = default!;
        public int DepartmentId { get; set; }


        // Navigation Property اختيارية
        public Office? Office { get; set; }
        public int? OfficeId { get; set; }
    }
}
