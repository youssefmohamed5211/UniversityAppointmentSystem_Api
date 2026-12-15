using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Enums;

namespace UniversityAppointmentSystem.Application.DTOs.AppointmentDTOs
{
    public class AppointmentQueryParam
    {
        public int? StudentId { get; set; }
        public int? StaffId { get; set; }
        public StaffStudentAppointmentstatus? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
