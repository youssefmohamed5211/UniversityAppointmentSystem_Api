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
            CreateMap<Courses, CoursesDto>()
                .ForMember(dest => dest.CreditHours, opt => opt.MapFrom(src => src.Credit_hours))
                .ForMember(dest => dest.MaxCapacity, opt => opt.MapFrom(src => src.Max_Capacity))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Is_Active))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.DeptName));
            CreateMap<CreateCourseDto, Courses>()
                .ForMember(dest => dest.Credit_hours, opt => opt.MapFrom(src => src.CreditHours))
                .ForMember(dest => dest.Max_Capacity, opt => opt.MapFrom(src => src.MaxCapacity));
        }
    }
}
