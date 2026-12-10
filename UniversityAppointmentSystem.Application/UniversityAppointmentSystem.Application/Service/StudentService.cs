using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.StudentDTOs;
using UniversityAppointmentSystem.Application.Specification;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Service
{
    public class StudentService : IStudentService
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IIdentityService identityService;
        private readonly ICurrentUserService _currentuser;
        public StudentService(ICurrentUserService currentUserService, IUnitOfWork unitOfWork, IMapper mapper, IIdentityService identityService, ICurrentUserService currentuserService)
        {
            _currentUserService = currentUserService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            this.identityService = identityService;
            _currentuser = currentuserService;
        }


        public async Task<Result<IReadOnlyList<StudentListDto>>> GetAllAsync(StudentQueryParam param)
        {
            var spec = new StudentSpecification(param);
            var result = await _unitOfWork.GetRepository<Student, int>().GetAllAsync(spec);
            var mappedresult=_mapper.Map<IReadOnlyList<StudentListDto>>(result);
            return Result<IReadOnlyList<StudentListDto>>.Ok(mappedresult);
        }

        public async Task<Result<StudentDto>> GetStudentByIdAsync(int studentId)
        {
            var result = await _unitOfWork.GetRepository<Student, int>().GetByIdAsync(studentId);
            if (result == null)
            {
               return Result<StudentDto>.Fail(Error.NotFound("Student.NotFound", $"Student with id {studentId} not found"));
            }
            var mappedResult = _mapper.Map<StudentDto>(result);
            return Result<StudentDto>.Ok(mappedResult);
        }
        public async Task<Result<bool>> CreateStudentAsync(CreateStudentDto studentDto)
        {
            var emailexist = await identityService.CheckEmailExist(studentDto.Email);
            if(emailexist.value==true)
            {
                return Result<bool>.Fail(Error.Failure("Email already exists"));
            }
            var result=await identityService.CreateUserAsync(studentDto.Email, studentDto.Password, "Student");
            if(!result.IsSuccess)
            {
                return Result<bool>.Fail(Error.Failure("Failed to create student"));
            }
            var student = _mapper.Map<Student>(studentDto);
            student.IdentityUserId = result.data;
             _unitOfWork.GetRepository<Student, int>().add(student);
            var saveResult = await _unitOfWork.SaveChangesAsync();
            if(saveResult <= 0)
            {
                await identityService.DeleteUserAsync(result.data);
                return Result<bool>.Fail(Error.Failure("Failed to create student"));
            }
            return Result<bool>.Ok(true);
        }

        public async Task<Result<bool>> DeleteStudentAsync(int studentId)
        {
            var student = await _unitOfWork.GetRepository<Student, int>().GetByIdAsync(studentId);
            if (student == null)
            {
                return Result<bool>.Fail(Error.NotFound("Student.NotFound", $"Student with id {studentId} not found"));
            }

            var hasRecords =
                await _unitOfWork.GetRepository<StaffStudentAppointment, int>().AnyAsync(a => a.StudentId == studentId) ||
                await _unitOfWork.GetRepository<StudentSubmission, int>().AnyAsync(s => s.StudentId == studentId) ||
                await _unitOfWork.GetRepository<FeedBack, int>().AnyAsync(f => f.StudentId == studentId) ||
                await _unitOfWork.GetRepository<MeetingAttendee, int>().AnyAsync(m => m.StudentId == studentId);
            if (hasRecords)
                return Result<bool>.Fail(Error.Conflict("Student.InUse",
                    "This student has appointments, submissions, feedback or meetings, so they can't be deleted"));
            var identityUserId = student.IdentityUserId;   

            _unitOfWork.GetRepository<Student, int>().delete(student);
            var saveResult = await _unitOfWork.SaveChangesAsync();
            if (saveResult <= 0)
            {
                return Result<bool>.Fail(Error.Failure("Failed to delete student"));
            }

            await identityService.DeleteUserAsync(identityUserId);   
            return Result<bool>.Ok(true);
        }

        public async Task<Result<StudentDto>> GetMyProfileAsync()
        {
            var userId = _currentuser.UserId;
            var student = await _unitOfWork.GetRepository<Student, int>().GetByIdAsync(userId);
            if (student == null)
                return Result<StudentDto>.Fail(Error.NotFound("Student.NotFound", "Student profile not found"));

            var mappedResult = _mapper.Map<StudentDto>(student);
            return Result<StudentDto>.Ok(mappedResult);
        }

        public async Task<Result<bool>> UpdateStudentAsync(int studentId, UpdateStudentDto dto)
        {
            var student = await _unitOfWork.GetRepository<Student, int>().GetByIdAsync(studentId);
            if (student == null)
                return Result<bool>.Fail(Error.NotFound("Student.NotFound", $"Student with id {studentId} not found"));

           var mappedstudent= _mapper.Map(dto, student);
            _unitOfWork.GetRepository<Student, int>().udpate(mappedstudent);
            var saved=await _unitOfWork.SaveChangesAsync();
            if(saved <= 0)
                return Result<bool>.Fail(Error.Failure("Student.UpdateFailed", $"Failed to update student with id {studentId}"));
            return Result<bool>.Ok(true);
        }

    }
}
