
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.DTOs.OfficesDTOs;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Profiles
{
    public class OfficeProfile:Profile
    {
        public OfficeProfile()
        {
            CreateMap<Office, OfficeDto>()
                .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department.DeptName));
            // Description is optional in the request but required in the database
            CreateMap<CreateOfficeDto, Office>()
                .ForMember(d => d.Description, o => o.MapFrom(s => s.Description ?? string.Empty));
            CreateMap<UpdateOfficeDto, Office>()
                .ForMember(d => d.Description, o => o.MapFrom(s => s.Description ?? string.Empty));
        }
    }
}
