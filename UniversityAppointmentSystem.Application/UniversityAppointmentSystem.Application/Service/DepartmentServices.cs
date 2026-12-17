using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities;


namespace UniversityAppointmentSystem.Application.Service
{
    public class DepartmentServices : IDepartmentService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper mapper;


        public DepartmentServices( IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<Result> CreateDepartmentAsync(CreateDepartmentDto model)
        {
            var exists =await _unitOfWork.GetRepository<Department, int>().AnyAsync(c => c.Code == model.Code);
            if (exists)
            {
                return Result.fail(Error.Conflict("Department.DuplicateCode", $"A department with the code '{model.Code}' already exists"));
            }            
            var map = mapper.Map<Department>(model);            
            _unitOfWork.GetRepository<Department, int>().add(map);
            var rows = await _unitOfWork.SaveChangesAsync();
            return rows > 0 ? Result.Ok() : Result.fail(Error.Failure("Failureoccurs"));            
        }

        public async Task<Result> DeleteDepartmentAsync(int Departmentid)
        {
            var department = await _unitOfWork.GetRepository<Department, int>().GetByIdAsync(Departmentid);
            if(department == null)
            {
                return Result.fail(Error.NotFound("NotFound.Failure","Department is not found"));
            }
            // The database refuses to delete a department that other rows still point to
            var inUse = await _unitOfWork.GetRepository<Courses, int>().AnyAsync(c => c.DepartmentId == Departmentid)
                || await _unitOfWork.GetRepository<Office, int>().AnyAsync(o => o.DepartmentId == Departmentid)
                || await _unitOfWork.GetRepository<Announcement, int>().AnyAsync(a => a.DepartmentId == Departmentid);
            if (inUse)
            {
                return Result.fail(Error.Conflict("Department.InUse", "This department still has courses, offices or announcements, so it can't be deleted"));
            }
             _unitOfWork.GetRepository<Department, int>().delete(department!);
            var rows =await _unitOfWork.SaveChangesAsync();
            return rows < 0 ? Result.fail(Error.Failure()) : Result.Ok();
        }

        public async Task<Result<IEnumerable<DepartmentDto>>> GetAllDepartmentsAsync()
        {
            var departments = await _unitOfWork.GetRepository<Department, int>().GetAllAsync();
            var MappedResult = mapper.Map<IEnumerable<DepartmentDto>>(departments);
            return Result<IEnumerable<DepartmentDto>>.Ok(MappedResult);
        }

        public async Task<Result> UpdateDepartmentAsync(int departmentId, CreateDepartmentDto model)
        {
            var repository = _unitOfWork.GetRepository<Department, int>();
            var department = await repository.GetByIdAsync(departmentId);
            if (department == null)
                return Result.fail(Error.NotFound("NotFound.Failure", "Department is not found"));
            if (await repository.AnyAsync(d => d.Code == model.Code && d.Id != departmentId))
                return Result.fail(Error.Conflict("Department.DuplicateCode", $"A department with the code '{model.Code}' already exists"));

            mapper.Map(model, department);
            repository.udpate(department);
            return await _unitOfWork.SaveChangesAsync() > 0 ? Result.Ok() : Result.fail(Error.Failure("Failed to update the department"));
        }
    }
}
