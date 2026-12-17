using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.DTOs.CoursesDTOs;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Contracts
{
    public interface ICourseService
    {
        Task<Result<IReadOnlyList<CoursesDto>>> GetAllCoursesAsync(CourseQueryParam param);
        Task<Result<CoursesDto>> GetCourseByIdAsync(int id);

        Task<Result<bool>>CreateCourseAsync(CreateCourseDto courseDto);
        Task<Result<bool>>DeleteCourseAsync(int id);
        Task<Result<bool>> UpdateCourseAsync(int id, CreateCourseDto courseDto);
        Task<Result<bool>> ToggleCourseStatusAsync(int id);
    }
}
