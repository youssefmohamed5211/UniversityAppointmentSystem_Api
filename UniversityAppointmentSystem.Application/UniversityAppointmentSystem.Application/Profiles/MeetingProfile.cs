using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.DTOs.MeetingDTOs;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Profiles
{
    public class MeetingProfile:Profile
    {
        public MeetingProfile()
        {
            CreateMap<Meeting, MeetingDto>()
                .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
                .ForMember(d => d.StaffName, o => o.MapFrom(s => $"{s.Staff.FirstName} {s.Staff.LastName}".Trim()))
                .ForMember(d => d.OfficeNumber, o => o.MapFrom(s => s.Office != null ? s.Office.Number : null))
                .ForMember(d => d.CourseName, o => o.MapFrom(s => s.Course != null ? s.Course.Name : null))
                .ForMember(d => d.AttendeesCount, o => o.MapFrom(s => s.Attendees.Count))
                .ForMember(d => d.Attendees, o => o.MapFrom(s => s.Attendees));  // بتتملا في الـ service

            CreateMap<MeetingAttendee, MeetingAttendeeDto>()
                .ForMember(d => d.StudentName, o => o.MapFrom(s => $"{s.Student.FirstName} {s.Student.LastName}".Trim()));
        }
    }
}
