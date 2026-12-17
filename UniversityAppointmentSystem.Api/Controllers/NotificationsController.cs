using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.NotificationDTos;

namespace UniversityAppointmentSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationRecipientService notificationService;

        public NotificationsController(INotificationRecipientService notificationService)
        {
            this.notificationService = notificationService;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<NotificationRecipientDto>>> GetAllNotificationOfCurrentUser([FromQuery] NotificationQueryParamter param)
        {
            var result = await notificationService.GetAllNotificationsRecivedOfcurrentUserAsync(param);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("all")]
        public async Task<ActionResult<IReadOnlyList<AdminNotificationDto>>> GetAllNotifications([FromQuery] NotificationQueryParamter param)
        {
            var result = await notificationService.GetAllNotifications(param);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }
        [Authorize]
        [HttpPut("read-all")]
        public async Task<ActionResult<bool>> MarkAllAsRead()
        {
            var result = await notificationService.MarkAllAsReadAsync();
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        [Authorize]
        [HttpPut("{notificationId:int}/read")]
        public async Task<ActionResult<bool>> MarkAsRead(int notificationId)
        {
            var result = await notificationService.MarkAsRead(notificationId);
            return result.IsSuccess ? Ok(result.data) : NotFound(result.Errors);
        }

        [HttpPost]
        [Authorize(Roles ="Staff,Admin")]
        public async Task<ActionResult<bool>>CreateNotficationAsync(Createnotificationdto dto)
        {
            var result = await notificationService.CreateNotificationAsync(dto);
            return result.IsSuccess ? Ok(result.data) : NotFound(result.Errors);
        }
    }
}
