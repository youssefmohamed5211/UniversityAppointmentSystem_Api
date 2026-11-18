using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Common;

namespace UniversityAppointmentSystem.Domain.Entities
{
    public class Requirment : BaseEntity<int>
    {
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public DateTime DueDate { get; set; }
        public int MeetingId { get; set; }
        public Meeting Meeting { get; set; } = default!;
        public ICollection<StudentSubmission> studentSubmissions { get; set; } = new HashSet<StudentSubmission>();
    }
}
