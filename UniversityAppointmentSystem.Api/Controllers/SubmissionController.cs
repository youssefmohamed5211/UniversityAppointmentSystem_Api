using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.SubmissionsDTO;

namespace UniversityAppointmentSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubmissionController : ControllerBase
    {
        private readonly ISubmissionService submissionService;

        public SubmissionController(ISubmissionService submissionService)
        {
            this.submissionService = submissionService;
        }


        [Authorize(Roles = "Student")]
        [HttpPost]
        public async Task<ActionResult<bool>> Submit(SubmitDto dto)
        {
            var result = await submissionService.SubmitAsync(dto);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }


        [Authorize(Roles = "Student")]
        [HttpGet("my")]
        public async Task<ActionResult<IReadOnlyList<SubmissionDto>>> GetMySubmissions()
        {
            var result = await submissionService.GetMySubmissionsAsync();
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }


        [Authorize(Roles = "Staff,Admin")]
        [HttpGet("requirement/{requirementId:int}")]
        public async Task<ActionResult<IReadOnlyList<SubmissionDto>>> GetSubmissionsByRequirement(int requirementId)
        {
            var result = await submissionService.GetSubmissionsByRequirementAsync(requirementId);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }


        [Authorize(Roles = "Staff,Admin")]
        [HttpPut("{id:int}/grade")]
        public async Task<ActionResult<bool>> GradeSubmission(int id, GradeSubmissionDto dto)
        {
            var result = await submissionService.GradeSubmissionAsync(id, dto);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }
    }
}
