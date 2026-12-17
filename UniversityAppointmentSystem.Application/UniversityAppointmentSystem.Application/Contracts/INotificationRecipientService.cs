using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.DTOs.NotificationDTos;

namespace UniversityAppointmentSystem.Application.Contracts
{
    public interface INotificationRecipientService
    {
        Task<Result<IReadOnlyList<NotificationRecipientDto>>> GetAllNotificationsRecivedOfcurrentUserAsync(NotificationQueryParamter param);
        Task<Result<IReadOnlyList<AdminNotificationDto>>> GetAllNotifications(NotificationQueryParamter param);
        Task<Result<bool>> MarkAsRead(int notificationid);
        Task<Result<bool>> MarkAllAsReadAsync();
        Task<Result<bool>> CreateNotificationAsync(Createnotificationdto dto);
        Task<Result<bool>> SendAsync(IEnumerable<int> receiverIds, string title, string message, int? senderId = null);
    }
}
