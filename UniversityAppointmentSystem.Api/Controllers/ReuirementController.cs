using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.RequirmentsDTOs;

namespace UniversityAppointmentSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReuirementController : ControllerBase
    {
        private readonly IRequirementService requirementService;

        public ReuirementController(IRequirementService requirementService)
        {
            this.requirementService = requirementService;
        }


        [Authorize(Roles = "Staff,Admin")]
        [HttpPost]
        public async Task<ActionResult<bool>> CreateRequirement(CreateRequirementDto dto)
        {
            var result = await requirementService.CreateRequirementAsync(dto);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }


        [Authorize(Roles = "Staff,Admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<bool>> DeleteRequirement(int id)
        {
            var result = await requirementService.DeleteRequirementAsync(id);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        [Authorize]
        [HttpGet("meeting/{meetingId:int}")]
        public async Task<ActionResult<IReadOnlyList<RequirementDto>>> GetRequirementsByMeeting(int meetingId)
        {
            var result = await requirementService.GetRequirementsByMeetingAsync(meetingId);
            return result.IsSuccess ? Ok(result.data) : NotFound(result.Errors);
        }


        [Authorize(Roles = "Student,Staff")]
        [HttpGet("my")]
        public async Task<ActionResult<IReadOnlyList<RequirementDto>>> GetMyRequirements()
        {
            var result = await requirementService.GetMyRequirementsAsync();
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }
    }
}
