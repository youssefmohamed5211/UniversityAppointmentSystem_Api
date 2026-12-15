using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.DTOs.NotificationDTos;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Profiles
{
    public class NotificationProfile : Profile
    {
        public NotificationProfile()
        {
            CreateMap<NotificationRecipient, NotificationRecipientDto>()
                .ForMember(d => d.Title, o => o.MapFrom(s => s.Notification.Title))
                .ForMember(d => d.Message, o => o.MapFrom(s => s.Notification.Message))
                .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.Notification.CreatedAt))
                .ForMember(d => d.SenderUserName, o => o.MapFrom(s =>
                    s.Notification.Sender != null
                        ? $"{s.Notification.Sender.FirstName} {s.Notification.Sender.LastName}".Trim() : "System")).
                        ForMember(d => d.Id, o => o.MapFrom(s => s.NotificationId));

                CreateMap<NotificationRecipient, AdminNotificationDto>()
                    .ForMember(d => d.Title, o => o.MapFrom(s => s.Notification.Title))
                    .ForMember(d => d.Message, o => o.MapFrom(s => s.Notification.Message))
                    .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.Notification.CreatedAt))
                    .ForMember(d => d.SenderName, o => o.MapFrom(s =>
                        s.Notification.Sender != null
                            ? $"{s.Notification.Sender.FirstName} {s.Notification.Sender.LastName}".Trim()
                            : "System"))
                    .ForMember(d => d.ReceiverName, o => o.MapFrom(s =>
                        $"{s.Receiver.FirstName} {s.Receiver.LastName}".Trim()))
                    .ForMember(d => d.ReceiverRole, o => o.MapFrom(s =>
                        s.Receiver is Student ? "Student" :
                        s.Receiver is Staff ? "Staff" :
                        s.Receiver is Adminstrator ? "Admin" : "Unknown"));


            CreateMap<Createnotificationdto, Notification>()
         .ForMember(dest => dest.Id, opt => opt.Ignore())
         .ForMember(dest => dest.SenderId, opt => opt.Ignore())
         .ForMember(dest => dest.Sender, opt => opt.Ignore())
         .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
         .ForMember(dest => dest.Recipients, opt => opt.Ignore());
        }
    }
}
