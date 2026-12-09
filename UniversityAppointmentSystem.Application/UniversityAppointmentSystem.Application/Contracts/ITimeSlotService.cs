using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.DTOs.TimeSlotDtos;

namespace UniversityAppointmentSystem.Application.Contracts
{
    public interface ITimeSlotService
    {
        Task<Result<bool>> CreateTimeSlot(CreateTimeSlotDto dto);
        Task<Result<IReadOnlyList<TimeSlotDto>>> GetAllTimeSlotsAsync(TimeSlotQueryParam param);
        Task<Result<IReadOnlyList<TimeSlotDto>>> GetMyCurrentTimeSlotsAsync(TimeSlotQueryParam param);
        Task<Result<bool>> UpdateTimeSlotAsyncc(int TimeSlotId,UpdateTimeSlotDto dto);
        Task<Result<bool>> DeleteTimeSlot(int TimeSlotId);
    }
}
