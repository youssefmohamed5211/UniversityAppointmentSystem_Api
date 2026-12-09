using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.DTOs.TimeSlotDtos;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Profiles
{
    public class TimeSlotsProfile:Profile
    {
        public TimeSlotsProfile()
        {
            CreateMap<TimeSlots, TimeSlotDto>()
                .ForMember(dest => dest.StaffName,
                           o => o.MapFrom(src => $"{src.Staff.FirstName} {src.Staff.LastName}".Trim()));
            CreateMap<CreateTimeSlotDto, TimeSlots>();
            CreateMap<UpdateTimeSlotDto, TimeSlots>();
        }
    }
}
