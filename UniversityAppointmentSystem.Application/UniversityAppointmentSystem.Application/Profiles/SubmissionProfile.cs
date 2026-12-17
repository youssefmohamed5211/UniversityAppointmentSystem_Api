using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.DTOs.SubmissionsDTO;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Profiles
{
    public class SubmissionProfile:Profile
    {
        public SubmissionProfile()
        {
            CreateMap<StudentSubmission, SubmissionDto>()
                .ForMember(d => d.RequirementTitle, o => o.MapFrom(s => s.Requirement.Title))
                .ForMember(d => d.DueDate, o => o.MapFrom(s => s.Requirement.DueDate))
                .ForMember(d => d.StudentName, o => o.MapFrom(s => $"{s.Student.FirstName} {s.Student.LastName}".Trim()))
                .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));
        }
    }
}
