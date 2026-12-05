using Microsoft.AspNetCore.Authorization;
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


        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<bool>>CreateOfficeAsync(CreateOfficeDto model)
        {
            var result =await  _officeService.CreateOfficeAsync(model);
            if (result.IsSuccess)
                return Ok(result);
            return Failed(result.Errors);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var result = await _officeService.DeleteOfficeAsync(id);
            if (!result.IsSuccess)
                return Failed(result.Errors);

            return Ok(result.data);
        }


        // PUT api/Office/5


        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<bool>> UpdateOfficeAsync(int id, UpdateOfficeDto model)
        {
            var result =await  _officeService.UpdateOfficeAsync(id, model);
            if (!result.IsSuccess)
                return Failed(result.Errors);

            return Ok(result.data);
        }

        // PATCH api/Office/5/status  (switches Active on/off)
        [Authorize(Roles = "Admin")]
        [HttpPatch("{id:int}/status")]
        public async Task<ActionResult<bool>> ToggleStatus(int id)
        {
            var result = await _officeService.UpdateOfficeStatusAsync(id);
            if (!result.IsSuccess)
                return Failed(result.Errors);

            return Ok(result.data);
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
