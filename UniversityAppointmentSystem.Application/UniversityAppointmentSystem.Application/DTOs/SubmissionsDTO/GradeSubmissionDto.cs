using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Enums;

namespace UniversityAppointmentSystem.Application.DTOs.SubmissionsDTO
{
    public class GradeSubmissionDto
    {
        [Range(typeof(decimal), "0", "100", ParseLimitsInInvariantCulture = true)]
        public decimal Grade { get; set; }

        [MaxLength(1000)]
        public string? Feedback { get; set; }

        public Requirment_status Status { get; set; }
    }
}
