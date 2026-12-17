using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs;
using UniversityAppointmentSystem.Application.Service;

namespace UniversityAppointmentSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            this.departmentService = departmentService;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<DepartmentDto>>> GetAllDepartments()
        {
            var result =await departmentService.GetAllDepartmentsAsync();
            if (result.IsSuccess)
            {
                return Ok(result);
            }
            return NotFound(result.Errors);
           
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult> CreateDepartment(CreateDepartmentDto dto)
        {
            var result = await departmentService.CreateDepartmentAsync(dto);
            if (result.IsSuccess)
                return Ok(result);
            return Failed(result.Errors);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDepartment(int id)
        {
            var result=await departmentService.DeleteDepartmentAsync(id);
            if (result.IsSuccess)
                return Ok(result);
            return Failed(result.Errors);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateDepartment(int id, CreateDepartmentDto dto)
        {
            var result = await departmentService.UpdateDepartmentAsync(id, dto);
            return result.IsSuccess ? Ok(result) : Failed(result.Errors);
        }

        // Picks the HTTP status that matches the kind of error
        private ActionResult Failed(IReadOnlyList<Error> errors) => errors[0].ErrorType switch
        {
            ErrorType.NotFound => NotFound(errors),
            ErrorType.Conflict => Conflict(errors),
            _ => BadRequest(errors)
        };
    }
}
