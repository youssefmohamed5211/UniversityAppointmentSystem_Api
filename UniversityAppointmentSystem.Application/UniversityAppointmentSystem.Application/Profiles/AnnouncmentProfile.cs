using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.DTOs.AnnouncmentDTOs;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Profiles
{
    public class AnnouncmentProfile:Profile
    {
        public AnnouncmentProfile()
        {
            // Entity -> DTO
            CreateMap<Announcement, AnnouncmentDTo>()
                .ForMember(d => d.PublisherName, o => o.MapFrom(s =>
                    $"{s.Publisher.FirstName} {s.Publisher.LastName}".Trim()))
                .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department.DeptName))
                .ForMember(d => d.OfficeNumber, o => o.MapFrom(s => s.Office != null ? s.Office.Number : null))
                .ForMember(d => d.Status, o => o.MapFrom(s =>
                    s.PublishedAt == null ? "Draft" :
                    s.PublishedAt > DateTime.UtcNow ? "Scheduled" :
                    (s.ExpiredAt != null && s.ExpiredAt <= DateTime.UtcNow) ? "Expired" :
                    "Published"));

            

            CreateMap<CreateAnnouncementDto, Announcement>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.PublisherId, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore());



            CreateMap<UpdateAnnouncementDto, Announcement>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.PublisherId, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore());
        }
    }
}
