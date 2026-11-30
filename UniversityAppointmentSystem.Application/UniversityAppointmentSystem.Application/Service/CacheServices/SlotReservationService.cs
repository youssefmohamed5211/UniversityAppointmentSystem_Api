using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Contracts.CacheContracts;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities.CacheModels;

namespace UniversityAppointmentSystem.Application.Service.CacheServices
{
    public class SlotReservationService : ISlotReservationService
    {
        private readonly ISlotReservationRepo _slotReservationRepo;

        public SlotReservationService(ISlotReservationRepo slotReservationRepo)
        {
            _slotReservationRepo = slotReservationRepo;
        }

        public async Task<bool> ReserveAsync(int timeSlotId, int studentId)
        {
            return await _slotReservationRepo.TryReserveAsync(new SlotReservation
            {
                TimeSlotId = timeSlotId,
                StudentId = studentId
            });
        }
        public async Task<bool> CancelAsync(int timeSlotId,int studentId)
        {
            var hold = await _slotReservationRepo.GetReservationAsync(timeSlotId);
            if(hold is null&& !(hold.StudentId==studentId))
            {
                return false;
            }
            return await _slotReservationRepo.DeleteReverseAsync(timeSlotId);
        }

        public Task<bool> ConfirmAsync(int timeSlotId, int studentId)
        {
            throw new NotImplementedException();
        }


    }
}
