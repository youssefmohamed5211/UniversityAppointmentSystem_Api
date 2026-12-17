using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.MeetingDTOs;

namespace UniversityAppointmentSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MeetingController : ControllerBase
    {

        private readonly IMeetingService meetingService;

        public MeetingController(IMeetingService meetingService)
        {
            this.meetingService = meetingService;
        }


        [Authorize(Roles = "Student,Staff")]
        [HttpGet("my")]
        public async Task<ActionResult<IReadOnlyList<MeetingDto>>> GetMyMeetings([FromQuery] MeetingQueryParam param)
        {
            var result = await meetingService.GetMyMeetingsAsync(param);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<MeetingDto>>> GetAllMeetings([FromQuery] MeetingQueryParam param)
        {
            var result = await meetingService.GetAllMeetingsAsync(param);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }


        [Authorize(Roles = "Staff,Admin")]
        [HttpGet("students")]
        public async Task<ActionResult<IReadOnlyList<MeetingStudentDto>>> GetStudents()
        {
            var result = await meetingService.GetInvitableStudentsAsync();
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        [Authorize(Roles = "Staff,Admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<bool>> UpdateMeeting(int id, CreateMeetingDto dto)
        {
            var result = await meetingService.UpdateMeetingAsync(id, dto);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        [Authorize]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<MeetingDto>> GetMeetingById(int id)
        {
            var result = await meetingService.GetMeetingByIdAsync(id);
            return result.IsSuccess ? Ok(result.data) : NotFound(result.Errors);
        }


        [Authorize(Roles = "Staff")]
        [HttpPost]
        public async Task<ActionResult<bool>> CreateMeeting(CreateMeetingDto dto)
        {
            var result = await meetingService.CreateMeetingAsync(dto);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }



        [Authorize(Roles = "Staff,Admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<bool>> DeleteMeeting(int id)
        {
            var result = await meetingService.DeleteMeetingAsync(id);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }


        [Authorize(Roles = "Staff,Admin")]
        [HttpPost("{id:int}/attendees")]
        public async Task<ActionResult<bool>> AddAttendees(int id, AddAttendeeDto dto)
        {
            var result = await meetingService.AddAttendeesAsync(id, dto);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }


        [Authorize(Roles = "Staff,Admin")]
        [HttpDelete("{id:int}/attendees/{studentId:int}")]
        public async Task<ActionResult<bool>> RemoveAttendee(int id, int studentId)
        {
            var result = await meetingService.RemoveAttendeeAsync(id, studentId);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }
    }
}
