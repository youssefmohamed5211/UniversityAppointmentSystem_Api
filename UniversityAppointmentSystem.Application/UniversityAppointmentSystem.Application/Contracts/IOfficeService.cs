using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.DTOs.OfficesDTOs;

namespace UniversityAppointmentSystem.Application.Contracts
{
    public interface IOfficeService
    {
        Task<Result<IReadOnlyList<OfficeDto>>> GetAllOfficesAsync(OfficeQueryParam param);
        Task<Result<bool>> CreateOfficeAsync(CreateOfficeDto model);
        Task<Result<bool>> UpdateOfficeAsync(int id, UpdateOfficeDto model);
        Task<Result<bool>> DeleteOfficeAsync(int Id);
        Task<Result<bool>> UpdateOfficeStatusAsync(int id);
    }
}
