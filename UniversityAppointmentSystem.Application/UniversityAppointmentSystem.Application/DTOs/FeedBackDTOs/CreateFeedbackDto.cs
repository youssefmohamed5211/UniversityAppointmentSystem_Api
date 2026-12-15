using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.FeedBackDTOs
{
    public class CreateFeedbackDto
    {
            [Required]
            public int StaffId { get; set; }

            [Range(1, 5)]
            public int Rating { get; set; }

            [MaxLength(1000)]
            public string? Comments { get; set; }
    }
}
