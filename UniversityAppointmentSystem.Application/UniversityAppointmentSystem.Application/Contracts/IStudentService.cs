using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.DTOs.StudentDTOs;

namespace UniversityAppointmentSystem.Application.Contracts
{
    public interface IStudentService
    {
         Task<Result<StudentListDto>> GetStudentByIdAsync(int studentId);
         Task<Result<IReadOnlyList<StudentListDto>>> GetAllAsync(StudentQueryParam param);
         Task<Result<bool>> CreateStudentAsync(CreateStudentDto studentDto);
        Task<Result<bool>> UpdateStudentAsync(int studentId, UpdateStudentDto dto);
        Task<Result<bool>> DeleteStudentAsync(int studentId);
         Task<Result<StudentDto>> GetMyProfileAsync();

    }
}
