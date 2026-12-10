using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.StudentDTOs;
using UniversityAppointmentSystem.Application.Service;

namespace UniversityAppointmentSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet("all")]
        [Authorize(Roles="Admin")]
        public async Task<ActionResult<IReadOnlyList<StudentListDto>>> GetAllStudents([FromQuery]StudentQueryParam param)
        {
            var result =await _studentService.GetAllAsync(param);
            return result.IsSuccess == true ? Ok(result.data) : NotFound(result.Errors);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<bool>> CreateStudent(CreateStudentDto dto)
        {
            var result = await _studentService.CreateStudentAsync(dto);
            return result.IsSuccess
                ? StatusCode(StatusCodes.Status201Created)
                : BadRequest(result.Errors);
        }



        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<bool>> DeleteStudent(int id)
        {
            var result = await _studentService.DeleteStudentAsync(id);
            return result.IsSuccess ? Ok(result) : BadRequest(result.Errors);
        }


        // GET api/student/9
        [Authorize(Roles = "Admin")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<StudentDto>> GetStudentById(int id)
        {
            var result = await _studentService.GetStudentByIdAsync(id);
            return result.IsSuccess ? Ok(result.data) : NotFound(result.Errors);
        }

        [Authorize(Roles = "Student")]
        [HttpGet("me")]
        public async Task<ActionResult<StudentDto>> GetMyProfile()
        {
            var result = await _studentService.GetMyProfileAsync();
            if (!result.IsSuccess)
                return NotFound(result.Errors);
            return Ok(result.data);
        }


        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateStudent(int id, UpdateStudentDto dto)
        {
            var result = await _studentService.UpdateStudentAsync(id, dto);
            return result.IsSuccess ? Ok(result.data) : BadRequest(result.Errors);
        }
    }
}
