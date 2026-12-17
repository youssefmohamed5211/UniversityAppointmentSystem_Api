using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.DTOs;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Contracts
{
    public interface IDepartmentService
    {
        public Task<Result<IEnumerable<DepartmentDto>>> GetAllDepartmentsAsync();
        public Task<Result> CreateDepartmentAsync(CreateDepartmentDto model);
        public Task<Result> DeleteDepartmentAsync(int Departmentid);
        public Task<Result> UpdateDepartmentAsync(int departmentId, CreateDepartmentDto model);
    }
}
