using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
        [HttpPost]
        public async Task<ActionResult> CreateDepartment(CreateDepartmentDto dto)
        {
            var result = await departmentService.CreateDepartmentAsync(dto);
            if (result.IsSuccess)
                return Ok(result);
            return NotFound(result.Errors);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDepartment(int id)
        {
            var result=await departmentService.DeleteDepartmentAsync(id);
            if (result.IsSuccess)
                return Ok(result);
            return NotFound(result.Errors);

        }





    }
}
