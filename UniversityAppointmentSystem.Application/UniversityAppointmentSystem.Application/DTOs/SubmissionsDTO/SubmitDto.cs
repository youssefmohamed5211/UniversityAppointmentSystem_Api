using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.DTOs.SubmissionsDTO
{
    public class SubmitDto
    {
        [Required]
        public int RequirementId { get; set; }

        [Required, MaxLength(500)]
        public string FilePath { get; set; } = default!;
    }
}
