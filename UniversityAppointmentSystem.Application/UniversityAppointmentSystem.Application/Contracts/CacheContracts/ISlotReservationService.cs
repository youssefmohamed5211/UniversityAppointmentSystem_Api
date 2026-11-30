using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Application.Contracts.CacheContracts
{
    public interface ISlotReservationService
    {
        Task<bool> ReserveAsync(int timeSlotId, int studentId);
        Task<bool> ConfirmAsync(int timeSlotId, int studentId);
        Task<bool> CancelAsync(int timeSlotId, int studentId);
    }
}
