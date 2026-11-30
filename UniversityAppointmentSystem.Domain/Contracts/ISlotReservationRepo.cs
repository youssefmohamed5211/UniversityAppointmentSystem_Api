using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities;
using UniversityAppointmentSystem.Domain.Entities.CacheModels;

namespace UniversityAppointmentSystem.Domain.Contracts
{
    public interface ISlotReservationRepo
    {
        public Task<SlotReservation?> GetReservationAsync(int timeslotid);
        public Task<bool> TryReserveAsync(SlotReservation reservation,TimeSpan? TTl=null);
        public Task<bool> DeleteReverseAsync(int timeslotid);
    }
}
