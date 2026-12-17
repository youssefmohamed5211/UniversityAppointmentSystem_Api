using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.MeetingDTOs
{
    public class CreateMeetingDto
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = default!;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        public string? OnlineLink { get; set; }   
        public int? OfficeId { get; set; }        
        public int? CourseId { get; set; }       

        public List<int> StudentIds { get; set; } = new();

    }
}
