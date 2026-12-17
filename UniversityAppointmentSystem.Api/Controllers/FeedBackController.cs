using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.FeedBackDTOs;

namespace UniversityAppointmentSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedBackController : ControllerBase
    {
        private readonly IFeedbackService feedbackService;

        public FeedBackController(IFeedbackService feedbackService)
        {
            this.feedbackService = feedbackService;
        }

        // POST api/feedbacks   { "staffId": 3, "rating": 5, "comments": "Great!" }
        [Authorize(Roles = "Student")]
        [HttpPost]
        public async Task<ActionResult<bool>> CreateFeedback(CreateFeedbackDto dto)
        {
            var result = await feedbackService.CreateFeedbackAsync(dto);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        // GET api/feedbacks/staff/3
        [Authorize]
        [HttpGet("staff/{staffId:int}")]
        public async Task<ActionResult<StaffFeedbackSummaryDto>> GetStaffFeedbacks(int staffId)
        {
            var result = await feedbackService.GetStaffFeedbacksAsync(staffId);
            return result.IsSuccess ? Ok(result.data) : NotFound(result.Errors);
        }

        // GET api/feedbacks/my
        [Authorize(Roles = "Student,Staff")]
        [HttpGet("my")]
        public async Task<ActionResult<IReadOnlyList<FeedbackDto>>> GetMyFeedbacks()
        {
            var result = await feedbackService.GetMyFeedbacksAsync();
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        // DELETE api/feedbacks/5
        [Authorize(Roles = "Student,Admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<bool>> DeleteFeedback(int id)
        {
            var result = await feedbackService.DeleteFeedbackAsync(id);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }
    }
}
