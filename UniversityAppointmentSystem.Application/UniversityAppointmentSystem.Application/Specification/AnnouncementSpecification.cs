using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.DTOs.AnnouncmentDTOs;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Specification
{
    public class AnnouncementSpecification : BaseSpecification<Announcement, int>
    {
        
        public AnnouncementSpecification(AnnouncementQueryParam param, bool onlyActive, DateTime now)
        {
            AddCondition(a =>
                (!param.DepartmentId.HasValue || a.DepartmentId == param.DepartmentId.Value) &&
                (!param.OfficeId.HasValue || a.OfficeId == param.OfficeId.Value) &&
                (!param.PublisherId.HasValue || a.PublisherId == param.PublisherId.Value) &&
                (string.IsNullOrEmpty(param.Search) ||
                    a.Title.Contains(param.Search) || a.Content.Contains(param.Search)) &&
                (!onlyActive ||
                    (a.PublishedAt != null && a.PublishedAt <= now &&
                     (a.ExpiredAt == null || a.ExpiredAt > now))));

            Addinclude(a => a.Publisher);
            Addinclude(a => a.Department);
            Addinclude(a => a.Office!);

            OrderbyDesc(a => a.CreatedAt);
        }

        // GetById: إعلان واحد بالناشر والقسم والمكتب
        public AnnouncementSpecification(int announcementId)
        {
            AddCondition(a => a.Id == announcementId);

            Addinclude(a => a.Publisher);
            Addinclude(a => a.Department);
            Addinclude(a => a.Office!);
        }
    }
}
