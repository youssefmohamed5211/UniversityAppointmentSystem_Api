using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.AnnouncmentDTOs
{
    public class AnnouncementQueryParam
    {
        public int? DepartmentId { get; set; }
        public int? OfficeId { get; set; }
        public int? PublisherId { get; set; }
        public string? Search { get; set; }
        public bool? IncludeInactive { get; set; }
    }
}
