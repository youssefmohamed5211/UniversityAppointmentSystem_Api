using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Enums;

namespace UniversityAppointmentSystem.Application.DTOs.StaffDTOs
{
    public class StaffDto
    {
            public int Id { get; set; }
            public string? FirstName { get; set; }
            public string? LastName { get; set; }
            public string FullName => $"{FirstName} {LastName}".Trim();
            public string? Photo { get; set; }
            public bool IsActive { get; set; }
            public StaffRole Position { get; set; }
            public string Phone { get; set; } = default!;
            public string Bio { get; set; } = default!;
            public DateTime HiredDate { get; set; }
            public int OfficeId { get; set; }
            public string OfficeNumber { get; set; } = default!;    
            public string DepartmentName { get; set; } = default!;   
        }
    }
