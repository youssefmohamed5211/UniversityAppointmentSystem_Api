using AutoMapper;
using UniversityAppointmentSystem.Application.DTOs.FeedBackDTOs;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Profiles
{
    public class FeedbackProfile : Profile
    {
        public FeedbackProfile()
        {
            CreateMap<FeedBack, FeedbackDto>()
                .ForMember(d => d.StudentName, o => o.MapFrom(s => $"{s.Student.FirstName} {s.Student.LastName}".Trim()))
                .ForMember(d => d.StaffName, o => o.MapFrom(s => $"{s.Staff.FirstName} {s.Staff.LastName}".Trim()));

            CreateMap<CreateFeedbackDto, FeedBack>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.StudentId, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore());
        }
    }
}
