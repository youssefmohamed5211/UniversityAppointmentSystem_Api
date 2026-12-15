using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.DTOs.AppointmentDTOs;

namespace UniversityAppointmentSystem.Application.Contracts
{
    public interface IAppointmentService
    {
        Task<Result<bool>> BookAppointmentAsync(BookAppointmentDto dto);

        Task<Result<IReadOnlyList<AppointmentDto>>> GetMyAppointmentsAsync(AppointmentQueryParam param);
        Task<Result<AppointmentDto>> GetAppointmentByIdAsync(int appointmentId);
        Task<Result<bool>> CancelAppointmentAsync(int appointmentId);

        Task<Result<bool>> ApproveAppointmentAsync(int appointmentId);
        Task<Result<bool>> RejectAppointmentAsync(int appointmentId);

        Task<Result<IReadOnlyList<AppointmentDto>>> GetAllAppointmentsAsync(AppointmentQueryParam param);
    }
}
