using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.MeetingDTOs
{
    public class MeetingQueryParam
    {
        public int? StaffId { get; set; }
        public int? StudentId { get; set; }
        public int? CourseId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
