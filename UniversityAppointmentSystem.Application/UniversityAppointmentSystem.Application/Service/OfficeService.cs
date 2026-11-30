using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.OfficesDTOs;
using UniversityAppointmentSystem.Application.Specification;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Service
{
    public class OfficeService : IOfficeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OfficeService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<bool>> CreateOfficeAsync(CreateOfficeDto model)
        {
            var department = await _unitOfWork.GetRepository<Department, int>().GetByIdAsync(model.DepartmentId);
            if (department is null)
                return Result<bool>.Fail(Error.NotFound("Department.NotFound", $"Department {model.DepartmentId} not found"));
            var isDuplicate = await  _unitOfWork.GetRepository<Office, int>().AnyAsync(x => x.Number == model.Number);
            if (isDuplicate)
                return Result<bool>.Fail(Error.Conflict("Office.DuplicateNumber", $"Office number {model.Number} already exists"));

            var mappedOffice = _mapper.Map<Office>(model);
            _unitOfWork.GetRepository<Office, int>().add(mappedOffice);
            var save=await _unitOfWork.SaveChangesAsync();
            if (save > 0)
                return Result<bool>.Ok(true);
            return Result<bool>.Fail(Error.Failure("Office.CreateFailed", $"Office number {model.Number} failed to be added"));

        }

        public async Task<Result<IReadOnlyList<OfficeDto>>> GetAllOfficesAsync(OfficeQueryParam param)
        {
            var spec = new OfficeWithDepartmentSpecification(param);
            var offices = await _unitOfWork.GetRepository<Office,int>().GetAllAsync(spec);
            var mappedOffices = _mapper.Map<IReadOnlyList<OfficeDto>>(offices);
            return Result<IReadOnlyList<OfficeDto>>.Ok(mappedOffices);
        }
    }
}
