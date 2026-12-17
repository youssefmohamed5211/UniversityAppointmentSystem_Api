using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.AppointmentDTOs;

namespace UniversityAppointmentSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {

        private readonly IAppointmentService appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            this.appointmentService = appointmentService;
        }

        // POST api/appointments   { "timeSlotId": 1, "appointmentDate": "2026-12-20" }
        [Authorize(Roles = "Student")]
        [HttpPost]
        public async Task<ActionResult<bool>> BookAppointment(BookAppointmentDto dto)
        {
            var result = await appointmentService.BookAppointmentAsync(dto);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        // GET api/appointments/my?Status=Pending
        [Authorize(Roles = "Student,Staff")]
        [HttpGet("my")]
        public async Task<ActionResult<IReadOnlyList<AppointmentDto>>> GetMyAppointments([FromQuery] AppointmentQueryParam param)
        {
            var result = await appointmentService.GetMyAppointmentsAsync(param);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        // GET api/appointments?StaffId=3&FromDate=2026-12-01
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<AppointmentDto>>> GetAllAppointments([FromQuery] AppointmentQueryParam param)
        {
            var result = await appointmentService.GetAllAppointmentsAsync(param);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        // GET api/appointments/5
        [Authorize]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<AppointmentDto>> GetAppointmentById(int id)
        {
            var result = await appointmentService.GetAppointmentByIdAsync(id);
            return result.IsSuccess ? Ok(result.data) : NotFound(result.Errors);
        }

        // PUT api/appointments/5/approve
        [Authorize(Roles = "Staff,Admin")]
        [HttpPut("{id:int}/approve")]
        public async Task<ActionResult<bool>> ApproveAppointment(int id)
        {
            var result = await appointmentService.ApproveAppointmentAsync(id);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        // PUT api/appointments/5/reject
        [Authorize(Roles = "Staff,Admin")]
        [HttpPut("{id:int}/reject")]
        public async Task<ActionResult<bool>> RejectAppointment(int id)
        {
            var result = await appointmentService.RejectAppointmentAsync(id);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        // PUT api/appointments/5/cancel
        [Authorize]
        [HttpPut("{id:int}/cancel")]
        public async Task<ActionResult<bool>> CancelAppointment(int id)
        {
            var result = await appointmentService.CancelAppointmentAsync(id);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }


    }
}
