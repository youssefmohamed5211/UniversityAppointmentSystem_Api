using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.DTOs.AppointmentDTOs;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Profiles
{
    public class AppointmentProfile:Profile
    {
        public AppointmentProfile()
        {
            CreateMap<StaffStudentAppointment, AppointmentDto>()
      .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
      .ForMember(d => d.StartTime, o => o.MapFrom(s => s.TimeSlot.StartTime))
      .ForMember(d => d.EndTime, o => o.MapFrom(s => s.TimeSlot.EndTime))
      .ForMember(d => d.StudentName, o => o.MapFrom(s => $"{s.Student.FirstName} {s.Student.LastName}".Trim()))
      .ForMember(d => d.StaffName, o => o.MapFrom(s => $"{s.Staff.FirstName} {s.Staff.LastName}".Trim()))
      .ForMember(d => d.OfficeNumber, o => o.MapFrom(s => s.TimeSlot.Office.Number));



        }
    }
}
