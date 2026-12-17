using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.DTOs.RequirmentsDTOs;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Profiles
{
    public class RequirementProfile:Profile
    {
        public RequirementProfile()
        {
            CreateMap<Requirment, RequirementDto>()
                .ForMember(d => d.MeetingTitle, o => o.MapFrom(s => s.Meeting.Title));

            CreateMap<CreateRequirementDto, Requirment>()
                .ForMember(d => d.Id, o => o.Ignore());     
        }
    }
}
