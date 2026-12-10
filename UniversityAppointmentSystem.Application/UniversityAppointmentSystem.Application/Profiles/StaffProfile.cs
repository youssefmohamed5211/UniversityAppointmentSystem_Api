using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.DTOs.StaffDTOs;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Profiles
{
    public class StaffProfile:Profile
    {
        public StaffProfile()
        {

            CreateMap<Staff, StaffDto>()
                .ForMember(d => d.Position, o => o.MapFrom(s => s.Role))
                .ForMember(d => d.OfficeNumber, o => o.MapFrom(s => s.Office.Number))
                .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Office.Department.DeptName));

            CreateMap<Staff, StaffListDto>()
                .ForMember(d => d.Position, o => o.MapFrom(s => s.Role))
                .ForMember(d => d.FullName, o => o.MapFrom(s => $"{s.FirstName} {s.LastName}".Trim()))
                .ForMember(d => d.OfficeNumber, o => o.MapFrom(s => s.Office.Number))
                .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Office.Department.DeptName));


            CreateMap<CreateStaffDto, Staff>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.IdentityUserId, o => o.Ignore())
                .ForMember(d => d.IsActive, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.Role, o => o.MapFrom(s => s.Position));

            CreateMap<UpdateStaffDto, Staff>()
                .ForMember(d => d.Role, o => o.MapFrom(s => s.Position));

            CreateMap<UpdateMyStaffProfileDto, Staff>()
                .ForAllMembers(o => o.Condition((src, dest, srcValue) => srcValue != null));

        }
    }
}
