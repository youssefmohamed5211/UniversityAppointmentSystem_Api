using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.DTOs;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Profiles
{
    public class DepartmentProfile:Profile
    {
        public DepartmentProfile()
        {
            CreateMap<Department, DepartmentDto>();
            // Description is optional in the request but required in the database
            CreateMap<CreateDepartmentDto, Department>()
                .ForMember(d => d.Description, o => o.MapFrom(s => s.Description ?? string.Empty));
        }
    }
}
