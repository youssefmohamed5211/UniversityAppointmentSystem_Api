using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.DTOs.NotificationDTos;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Specification
{
    public class NotificationRecipientWithUserSpecification : BaseSpecification<NotificationRecipient,int>
    {
        public NotificationRecipientWithUserSpecification(NotificationQueryParamter param)
        {
            AddCondition(x => (!param.NotificationId.HasValue || x.NotificationId == param.NotificationId.Value) &&
                                (!param.User_Id.HasValue || x.ReceiverId == param.User_Id)
                               && (string.IsNullOrEmpty(param.Role)
                               || (param.Role == "Student" && x.Receiver is Student)
                               || (param.Role == "Staff" && x.Receiver is Staff)
                               || (param.Role == "Admin" && x.Receiver is Adminstrator))
                               && (!param.time.HasValue || x.Notification.CreatedAt.Date == param.time.Value.Date)
                               && (string.IsNullOrEmpty(param.Search) || x.Notification.Title.Contains(param.Search)));



            Addinclude(x => x.Notification.Sender);
        }
    }
}
