using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.DTOs.RequirmentsDTOs;

namespace UniversityAppointmentSystem.Application.Contracts
{
    public interface IRequirementService
    {
        Task<Result<bool>> CreateRequirementAsync(CreateRequirementDto dto);
        Task<Result<bool>> DeleteRequirementAsync(int requirementId);
        Task<Result<IReadOnlyList<RequirementDto>>> GetRequirementsByMeetingAsync(int meetingId);
        Task<Result<IReadOnlyList<RequirementDto>>> GetMyRequirementsAsync();
    }
}
