using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using UniversityAppointmentSystem.Application.Contracts.CacheContracts;

namespace UniversityAppointmentSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Student,Admin")]
    public class SlotReservationController : ControllerBase
    {
        private readonly ISlotReservationService _slotReservationService;

        public SlotReservationController(ISlotReservationService slotReservationService)
        {
            _slotReservationService = slotReservationService;
        }

        [HttpPost("{timeslotid:int}/{studentid:int}")]
        public async Task<ActionResult> CreateReservation(int timeslotid,int studentid)
        {
            if (!IsAllowed(studentid))
                return Forbid();

            var reservation = await _slotReservationService.ReserveAsync(timeslotid, studentid);
            if (!reservation)
                return Conflict("This time slot is already reserved by someone else.");

            return Ok("Slot reserved for 2 Houres.");
        }
        [HttpDelete("{timeslotid:int}/{studentid:int}")]
        public async Task<ActionResult> CancleReservation(int timeslotid,int studentid)
        {
            if (!IsAllowed(studentid))
                return Forbid();

            var cancelreservation = await _slotReservationService.CancelAsync(timeslotid, studentid);
            if (!cancelreservation)
                return Conflict("feild to cancel Reservation no active member found with this Id in this Timeslot");

            return Ok("Slot Deleted from cache sucessfully ");
        }

        private bool IsAllowed(int studentId) =>
            User.IsInRole("Admin") || User.FindFirstValue(ClaimTypes.NameIdentifier) == studentId.ToString();
    }
}
