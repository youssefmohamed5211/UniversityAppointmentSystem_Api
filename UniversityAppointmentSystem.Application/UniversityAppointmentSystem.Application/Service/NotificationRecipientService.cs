using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.NotificationDTos;
using UniversityAppointmentSystem.Application.Specification;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Service
{
    public class NotificationRecipientService : INotificationRecipientService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService currentUserService;

        public NotificationRecipientService(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            _mapper = mapper;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<bool>> CreateNotificationAsync(Createnotificationdto dto)
        {
            if (dto.RecipientIds == null || !dto.RecipientIds.Any())
                return Result<bool>.Fail(
                    Error.Failure("At least one recipient is required"));

            var RecipientIds = dto.RecipientIds.Distinct().ToList();
            var notificationCreated = _mapper.Map<Notification>(dto);

            notificationCreated.CreatedAt = DateTime.UtcNow;
            notificationCreated.SenderId = currentUserService.UserId;

            unitOfWork.GetRepository<Notification, int>().add(notificationCreated);

            var rows = await unitOfWork.SaveChangesAsync();

            if (rows <= 0)
                return Result<bool>.Fail(
                    Error.Failure("Failed to create notification"));

            
            var recipientRepository =
                unitOfWork.GetRepository<NotificationRecipient, int>();

            foreach (var receiverId in RecipientIds)
            {
                recipientRepository.add(new NotificationRecipient
                {
                    NotificationId = notificationCreated.Id,
                    ReceiverId = receiverId,
                    IsRead = false
                });
            }

            rows = await unitOfWork.SaveChangesAsync();

            if (rows > 0)
                return Result<bool>.Ok(true);

            return Result<bool>.Fail(
                Error.Failure("Failed to create notification recipients"));
        }

        public async Task<Result<IReadOnlyList<AdminNotificationDto>>> GetAllNotifications(NotificationQueryParamter param)
        {
            var spec = new NotificationRecipientWithUserSpecification(param);
            var deliveries = await unitOfWork.GetRepository<NotificationRecipient, int>().GetAllAsync(spec);

            var mapped = _mapper.Map<IReadOnlyList<AdminNotificationDto>>(deliveries);
            return Result<IReadOnlyList<AdminNotificationDto>>.Ok(mapped);
        }

        public async Task<Result<IReadOnlyList<NotificationRecipientDto>>> GetAllNotificationsRecivedOfcurrentUserAsync(NotificationQueryParamter param)
        {
            param.User_Id = currentUserService.UserId;
            var spec = new NotificationRecipientWithUserSpecification(param);
            var UserNotif = await unitOfWork.GetRepository<NotificationRecipient, int>().GetAllAsync(spec);
            var map = _mapper.Map<IReadOnlyList<NotificationRecipientDto>>(UserNotif);
            return Result<IReadOnlyList<NotificationRecipientDto>>.Ok(map);
            
        }

        public async Task<Result<bool>> MarkAsRead(int notificationid)
        {
            var param = new NotificationQueryParamter
            {
                NotificationId = notificationid,
                User_Id = currentUserService.UserId 
            };

            var spec = new NotificationRecipientWithUserSpecification(param);
            var recipient = await unitOfWork.GetRepository<NotificationRecipient, int>().GetByIdAsync(spec);

            if (recipient == null)
                return Result<bool>.Fail(Error.NotFound("Notification.NotFound", "Notification not found"));

            if (recipient.IsRead)
                return Result<bool>.Ok(true);   

            recipient.IsRead = true;
            recipient.ReadAt = DateTime.UtcNow;

            unitOfWork.GetRepository<NotificationRecipient, int>().udpate(recipient);
            int rows = await unitOfWork.SaveChangesAsync();

            return rows > 0
                ? Result<bool>.Ok(true)
                : Result<bool>.Fail(Error.Failure("Failed to mark notification as read"));
        }


        public async Task<Result<bool>> MarkAllAsReadAsync()
        {
            var param = new NotificationQueryParamter { User_Id = currentUserService.UserId };
            var repository = unitOfWork.GetRepository<NotificationRecipient, int>();
            var mine = await repository.GetAllAsync(new NotificationRecipientWithUserSpecification(param));

            var unread = mine.Where(r => !r.IsRead).ToList();
            if (unread.Count == 0)
                return Result<bool>.Ok(true);

            var now = DateTime.UtcNow;
            foreach (var recipient in unread)
            {
                recipient.IsRead = true;
                recipient.ReadAt = now;
                repository.udpate(recipient);
            }

            var rows = await unitOfWork.SaveChangesAsync();
            return rows > 0
                ? Result<bool>.Ok(true)
                : Result<bool>.Fail(Error.Failure("Failed to mark notifications as read"));
        }

        public async Task<Result<bool>> SendAsync(IEnumerable<int> receiverIds, string title, string message, int? senderId = null)
        {
            // 1. شيل التكرار، واتأكد إن فيه مستقبلين
            var receivers = receiverIds.Distinct().ToList();
            if (receivers.Count == 0)
                return Result<bool>.Fail(Error.Failure("At least one recipient is required"));

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(message))
                return Result<bool>.Fail(Error.Failure("Title and message are required"));

            // 2. إشعار واحد، وجواه صف لكل مستقبِل
            var notification = new Notification
            {
                Title = title,
                Message = message,
                SenderId = senderId,              // null = إشعار من السيستم
                CreatedAt = DateTime.UtcNow,
                Recipients = receivers.Select(id => new NotificationRecipient
                {
                    ReceiverId = id,
                    IsRead = false
                }).ToList()
            };

            // 3. حفظ مرة واحدة: الإشعار والمستقبلين مع بعض
            unitOfWork.GetRepository<Notification, int>().add(notification);
            var rows = await unitOfWork.SaveChangesAsync();

            return rows > 0
                ? Result<bool>.Ok(true)
                : Result<bool>.Fail(Error.Failure("Failed to send notification"));
        }


    }
}
