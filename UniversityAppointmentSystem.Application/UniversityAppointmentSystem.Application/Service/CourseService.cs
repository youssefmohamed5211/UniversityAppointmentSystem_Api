using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.CoursesDTOs;
using UniversityAppointmentSystem.Application.Specification;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Service
{
    public class CourseService : ICourseService
    {
        private readonly IUnitOfWork _UnitOfWork;
        private readonly IMapper _mapper;

        public CourseService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _UnitOfWork = unitOfWork;
            _mapper = mapper;
        }


        public async Task<Result<IReadOnlyList<CoursesDto>>> GetAllCoursesAsync(CourseQueryParam param)
        {
            var spec=new CourseWithDepartmentSpecification(param);
            var courses= await _UnitOfWork.GetRepository<Courses,int>().GetAllAsync(spec);
            var mappedcourses = _mapper.Map<IReadOnlyList<CoursesDto>>(courses);
            return Result<IReadOnlyList<CoursesDto>>.Ok(mappedcourses);
        }

        public async Task<Result<CoursesDto>> GetCourseByIdAsync(int id)
        {
            var spec = new CourseWithDepartmentSpecification(id);
            var course = await _UnitOfWork.GetRepository<Courses, int>().GetByIdAsync(spec);

            if (course is null)
                return Result<CoursesDto>.Fail(Error.NotFound("Course.NotFound", $"Course with id {id} not found"));

            return Result<CoursesDto>.Ok(_mapper.Map<CoursesDto>(course));
        }
        public async Task<Result<bool>> CreateCourseAsync(CreateCourseDto courseDto)
        {
            var departmentExist=await _UnitOfWork.GetRepository<Department,int>().AnyAsync(d=>d.Id== courseDto.DepartmentId);
            if(!departmentExist)
                return Result<bool>.Fail(Error.NotFound("Department.NotFound", $"Department with id {courseDto.DepartmentId} not found"));

            var isDuplicate = await _UnitOfWork.GetRepository<Courses, int>().AnyAsync(c => c.Code == courseDto.Code);
            if (isDuplicate)
                return Result<bool>.Fail(Error.Conflict("Course.DuplicateCode", $"Course code {courseDto.Code} already exists"));

            var course = _mapper.Map<Courses>(courseDto);
             _UnitOfWork.GetRepository<Courses, int>().add(course);

            var savecourse =await  _UnitOfWork.SaveChangesAsync();
            if(savecourse>0)
                return Result<bool>.Ok(true);
            return Result<bool>.Fail(Error.Failure("Course.CreateFailed", $"Course {courseDto.Name} failed to be added"));
        }

        public async Task<Result<bool>> DeleteCourseAsync(int id)
        {
            var course =await _UnitOfWork.GetRepository<Courses, int>().GetByIdAsync(id);
            if (course is null)
                return Result<bool>.Fail(Error.NotFound("Course.NotFound", $"Course with id {id} not found"));
            var hasMeetings = await _UnitOfWork.GetRepository<Meeting, int>().AnyAsync(m => m.CourseId == id);
            if (hasMeetings)
                return Result<bool>.Fail(Error.Conflict("Course.InUse", "Course has related meetings. Deactivate it instead."));

            _UnitOfWork.GetRepository<Courses, int>().delete(course);
            var savechange=await _UnitOfWork.SaveChangesAsync();
            if(savechange > 0)
                return Result<bool>.Ok(true);
            return Result<bool>.Fail(Error.Failure("Course.DeleteFailed", $"Course with id {id} failed to be deleted"));
        }

        public async Task<Result<bool>> ToggleCourseStatusAsync(int id)
        {
            var course = await _UnitOfWork.GetRepository<Courses, int>().GetByIdAsync(id);
            if (course is null)
                return Result<bool>.Fail(Error.NotFound("Course.NotFound", $"Course with id {id} not found"));

            course.Is_Active = !course.Is_Active;   
            await _UnitOfWork.SaveChangesAsync();

            return Result<bool>.Ok(course.Is_Active);   
        }
    }
}
