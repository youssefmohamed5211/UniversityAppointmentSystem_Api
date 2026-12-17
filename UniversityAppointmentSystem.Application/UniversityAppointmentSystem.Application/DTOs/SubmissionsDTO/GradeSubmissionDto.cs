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
        [Range(0, 100)]
        public decimal Grade { get; set; }

        [MaxLength(1000)]
        public string? Feedback { get; set; }

        public Requirment_status Status { get; set; }
    }
}
