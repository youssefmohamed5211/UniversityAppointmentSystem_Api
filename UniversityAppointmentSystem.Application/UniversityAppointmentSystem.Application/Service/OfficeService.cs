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

        public async Task<Result<IReadOnlyList<OfficeDto>>> GetAllOfficesAsync(OfficeQueryParam param)
        {
            var spec = new OfficeWithDepartmentSpecification(param);
            var offices = await _unitOfWork.GetRepository<Office,int>().GetAllAsync(spec);
            var mappedOffices = _mapper.Map<IReadOnlyList<OfficeDto>>(offices);
            return Result<IReadOnlyList<OfficeDto>>.Ok(mappedOffices);
        }
    }
}
