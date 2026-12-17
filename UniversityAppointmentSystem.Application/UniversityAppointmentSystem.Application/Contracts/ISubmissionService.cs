using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.DTOs.SubmissionsDTO;

namespace UniversityAppointmentSystem.Application.Contracts
{
    public interface ISubmissionService
    {
        Task<Result<bool>> SubmitAsync(SubmitDto dto);


        Task<Result<IReadOnlyList<SubmissionDto>>> GetMySubmissionsAsync();


        Task<Result<IReadOnlyList<SubmissionDto>>> GetSubmissionsByRequirementAsync(int requirementId);


        Task<Result<bool>> GradeSubmissionAsync(int submissionId, GradeSubmissionDto dto);
    }
}
