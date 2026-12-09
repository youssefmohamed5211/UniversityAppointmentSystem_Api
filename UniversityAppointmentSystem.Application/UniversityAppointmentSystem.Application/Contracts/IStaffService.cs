using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.DTOs.StaffDTOs;

namespace UniversityAppointmentSystem.Application.Contracts
{
    public interface IStaffService
    {
        Task<Result<IReadOnlyList<StaffListDto>>> GetAllAsync(StaffQueryParam param);
        Task<Result<StaffDto>> GetStaffByIdAsync(int staffId);
        Task<Result<StaffDto>> GetMyProfileAsync();
        Task<Result<bool>> UpdateMyProfileAsync(UpdateMyStaffProfileDto dto);
        Task<Result<bool>> CreateStaffAsync(CreateStaffDto dto);
        Task<Result<bool>> UpdateStaffAsync(int staffId, UpdateStaffDto dto);
        Task<Result<bool>> DeleteStaffAsync(int staffId);
    }
}
