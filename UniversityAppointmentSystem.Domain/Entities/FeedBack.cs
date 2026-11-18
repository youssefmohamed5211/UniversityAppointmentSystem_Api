using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Common;

namespace UniversityAppointmentSystem.Domain.Entities
{
    public class FeedBack : BaseEntity<int>
    {

        [Range(1, 5, ErrorMessage = "Rating Should Be in range from 1 to 5")]
        public int Rating { get; set; }

        [MaxLength(1000)]
        public string? Comments { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int StudentId { get; set; }
        public Student Student { get; set; } = default!;

        public int StaffId { get; set; }
        public Staff Staff { get; set; } = default!;
    }
}
