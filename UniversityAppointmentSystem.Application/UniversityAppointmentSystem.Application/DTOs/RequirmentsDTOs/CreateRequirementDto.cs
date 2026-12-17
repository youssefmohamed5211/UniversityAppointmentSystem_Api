using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.RequirmentsDTOs
{
    public class CreateRequirementDto
    {
        [Required]
        public int MeetingId { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = default!;

        [Required, MaxLength(2000)]
        public string Description { get; set; } = default!;

        [Required]
        public DateTime DueDate { get; set; }
    }
}
