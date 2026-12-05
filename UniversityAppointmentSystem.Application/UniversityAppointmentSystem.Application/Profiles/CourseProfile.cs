using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.DTOs.CoursesDTOs;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Profiles
{
    public class CourseProfile : Profile
    {
        public CourseProfile()
        {
            CreateMap<Courses, CoursesDto>();
            CreateMap<CreateCourseDto, Courses>()
                .ForMember(dest => dest.Credit_hours, opt => opt.MapFrom(src => src.CreditHours))
                .ForMember(dest => dest.Max_Capacity, opt => opt.MapFrom(src => src.MaxCapacity));
        }
    }
}
