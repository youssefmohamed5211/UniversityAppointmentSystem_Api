using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.AnnouncmentDTOs
{
    public class AnnouncmentDTo
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string Content { get; set; } = default!;

        public DateTime? PublishedAt { get; set; }
        public DateTime? ExpiredAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = default!;      

        public int PublisherId { get; set; }
        public string? PublisherName { get; set; }

        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        public int? OfficeId { get; set; }
        public string? OfficeNumber { get; set; }
    }
}
