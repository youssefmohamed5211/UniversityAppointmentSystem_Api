using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.AnnouncmentDTOs
{
    public class CreateAnnouncementDto
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = default!;

        [Required, MaxLength(2000)]
        public string Content { get; set; } = default!;

        public DateTime? PublishedAt { get; set; }  
        public DateTime? ExpiredAt { get; set; }    

        [Required]
        public int DepartmentId { get; set; }

        public int? OfficeId { get; set; }
    }
}
