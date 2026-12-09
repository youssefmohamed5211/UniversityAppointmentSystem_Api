using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.StaffDTOs;

namespace UniversityAppointmentSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly IStaffService _staffService;

        public StaffController(IStaffService staffService)
        {
            _staffService = staffService;
        }

        // GET api/staff/all?DepartmentId=1&Position=0&Search=ali&Sort=namedesc
        [HttpGet("all")]
        public async Task<ActionResult<IReadOnlyList<StaffListDto>>> GetAllStaff([FromQuery] StaffQueryParam param)
       {
            var result = await _staffService.GetAllAsync(param);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        // GET api/staff/3
        [HttpGet("{id:int}")]
        public async Task<ActionResult<StaffDto>> GetStaffById(int id)
        {
            var result = await _staffService.GetStaffByIdAsync(id);
            return result.IsSuccess ? Ok(result.data) : NotFound(result.Errors);
        }

        // GET api/staff/me
        [Authorize(Roles = "Staff")]
        [HttpGet("me")]
        public async Task<ActionResult<StaffDto>> GetMyProfile()
        {
            var result = await _staffService.GetMyProfileAsync();
            return result.IsSuccess ? Ok(result.data) : NotFound(result.Errors);
        }

        // PUT api/staff/me
        [Authorize(Roles = "Staff")]
        [HttpPut("me")]
        public async Task<ActionResult> UpdateMyProfile(UpdateMyStaffProfileDto dto)
        {
            var result = await _staffService.UpdateMyProfileAsync(dto);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        // POST api/staff
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult> CreateStaff(CreateStaffDto dto)
        {
            var result = await _staffService.CreateStaffAsync(dto);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        // PUT api/staff/3
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateStaff(int id, UpdateStaffDto dto)
        {
            var result = await _staffService.UpdateStaffAsync(id, dto);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        // DELETE api/staff/3
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteStaff(int id)
        {
            var result = await _staffService.DeleteStaffAsync(id);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }
    }
}
