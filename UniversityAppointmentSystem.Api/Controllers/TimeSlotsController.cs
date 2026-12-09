using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.TimeSlotDtos;

namespace UniversityAppointmentSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeSlotsController : ControllerBase
    {
        private readonly ITimeSlotService timeSlotService;

        public TimeSlotsController(ITimeSlotService timeSlotService)
        {
            this.timeSlotService = timeSlotService;
        }

        [Authorize(Roles ="Student,Admin")]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<TimeSlotDto>>> GetAllAsync([FromQuery]TimeSlotQueryParam param)
        {
            var result = await timeSlotService.GetAllTimeSlotsAsync(param);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }
        [Authorize(Roles ="Staff")]
        [HttpPost]
        public async Task<ActionResult<bool>> CreateTimeSlotAsync(CreateTimeSlotDto dto)
        {
            var result = await timeSlotService.CreateTimeSlot(dto);
            return result.IsSuccess ? Ok(true) : BadRequest(result.Errors);
        }

        [Authorize(Roles = "Staff")]
        [HttpGet("my")]
        public async Task<ActionResult<IReadOnlyList<TimeSlotDto>>> GetMyTimeSlots([FromQuery] TimeSlotQueryParam param)
        {
            var result = await timeSlotService.GetMyCurrentTimeSlotsAsync(param);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        [Authorize(Roles = "Staff,Admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<bool>> DeleteTimeSlot(int id)
        {
            var result = await timeSlotService.DeleteTimeSlot(id);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }


        [Authorize(Roles = "Staff,Admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<bool>> UpdateTimeSlot(int id, UpdateTimeSlotDto dto)
        {
            var result = await timeSlotService.UpdateTimeSlotAsyncc(id, dto);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }
    }
}
