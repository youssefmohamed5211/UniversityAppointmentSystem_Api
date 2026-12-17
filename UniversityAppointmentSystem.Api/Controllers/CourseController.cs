using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.CoursesDTOs;

namespace UniversityAppointmentSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public async Task<ActionResult> GetAllCoursesAsync([FromQuery] CourseQueryParam param)
        {
            var result = await _courseService.GetAllCoursesAsync(param);
            if (result.IsSuccess)
                return Ok(result.data);
            return NotFound(result.Errors);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CoursesDto>> GetById(int id)
        {
            var result = await _courseService.GetCourseByIdAsync(id);
            if (!result.IsSuccess)
                return NotFound(result.Errors);
            return Ok(result.data);
        }

        [Authorize(Roles ="Admin")]
        [HttpPost]
        public async Task<ActionResult<bool>> Create(CreateCourseDto courseDto)
        {
            var result = await _courseService.CreateCourseAsync(courseDto);
            if (!result.IsSuccess)
                return BadRequest(result.Errors);
            return Ok(result.data);
        }


        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var result = await _courseService.DeleteCourseAsync(id);
            if (!result.IsSuccess)
                return BadRequest(result.Errors);
            return Ok(result.data);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<bool>> Update(int id, CreateCourseDto courseDto)
        {
            var result = await _courseService.UpdateCourseAsync(id, courseDto);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }

        // PATCH api/Course/5/status
        [Authorize(Roles = "Admin")]
        [HttpPatch("{id:int}/status")]
        public async Task<ActionResult<bool>> ToggleStatus(int id)
        {
            var result = await _courseService.ToggleCourseStatusAsync(id);
            if (!result.IsSuccess)
                return NotFound(result.Errors);
            return Ok(result.data);
        }




    }
}
