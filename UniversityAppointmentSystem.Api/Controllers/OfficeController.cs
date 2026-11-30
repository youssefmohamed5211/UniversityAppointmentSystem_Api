using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.OfficesDTOs;
using UniversityAppointmentSystem.Application.Specification;

namespace UniversityAppointmentSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfficeController : ControllerBase
    {
        private readonly IOfficeService _officeService;
        public OfficeController(IOfficeService officeService)
        {
            _officeService = officeService;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OfficeDto>>>GetAllAsync([FromQuery]OfficeQueryParam param)
        {
            var result = await _officeService.GetAllOfficesAsync(param);
            if (result.IsSuccess)
                return Ok(result.data);
            return NotFound(result.Errors);
        }
    }
}
