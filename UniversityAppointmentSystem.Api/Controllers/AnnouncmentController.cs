using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.AnnouncmentDTOs;

namespace UniversityAppointmentSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnnouncmentController : ControllerBase
    {
        private readonly IAnnouncementService announcementService;

        public AnnouncmentController(IAnnouncementService announcementService)
        {
            this.announcementService = announcementService;
        }


        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<AnnouncmentDTo>>> GetAllAnnouncements([FromQuery] AnnouncementQueryParam param)
        {
            var result = await announcementService.GetAllAnnouncementsAsync(param);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }


        [Authorize(Roles = "Admin,Staff")]
        [HttpGet("my")]
        public async Task<ActionResult<IReadOnlyList<AnnouncmentDTo>>> GetMyAnnouncements([FromQuery] AnnouncementQueryParam param)
        {
            var result = await announcementService.GetMyAnnouncementsAsync(param);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        [Authorize(Roles ="Admin")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<AnnouncmentDTo>> GetAnnouncementById(int id)
        {
            var result = await announcementService.GetAnnouncementByIdAsync(id);
            return result.IsSuccess ? Ok(result.data) : NotFound(result.Errors);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPost]
        public async Task<ActionResult<bool>> CreateAnnouncement(CreateAnnouncementDto dto)
        {
            var result = await announcementService.CreateAnnouncementAsync(dto);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }


        [Authorize(Roles = "Admin,Staff")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<bool>> UpdateAnnouncement(int id, UpdateAnnouncementDto dto)
        {
            var result = await announcementService.UpdateAnnouncementAsync(id, dto);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }


        [Authorize(Roles = "Admin,Staff")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<bool>> DeleteAnnouncement(int id)
        {
            var result = await announcementService.DeleteAnnouncementAsync(id);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }
    }
}
