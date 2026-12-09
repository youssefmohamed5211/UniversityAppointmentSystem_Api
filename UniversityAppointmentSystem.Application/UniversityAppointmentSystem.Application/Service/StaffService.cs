using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.StaffDTOs;
using UniversityAppointmentSystem.Application.Specification;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Service
{
    public class StaffService : IStaffService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IIdentityService identityService;
        private readonly ICurrentUserService _currentuser;

        public StaffService(IUnitOfWork unitOfWork, IMapper mapper,
                            IIdentityService identityService, ICurrentUserService currentuser)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            this.identityService = identityService;
            _currentuser = currentuser;
        }

        public async Task<Result<IReadOnlyList<StaffListDto>>> GetAllAsync(StaffQueryParam param)
        {
            var spec = new StaffSpecification(param);
            var staff = await _unitOfWork.GetRepository<Staff, int>().GetAllAsync(spec);

            var mappedResult = _mapper.Map<List<StaffListDto>>(staff);
            return Result<IReadOnlyList<StaffListDto>>.Ok(mappedResult);
        }


        public async Task<Result<StaffDto>> GetStaffByIdAsync(int staffId)
        {
            var spec = new StaffSpecification(staffId);
            var staff = await _unitOfWork.GetRepository<Staff, int>().GetByIdAsync(spec);
            if (staff == null)
                return Result<StaffDto>.Fail(Error.NotFound("Staff.NotFound", $"Staff with id {staffId} not found"));

            var mappedResult = _mapper.Map<StaffDto>(staff);
            return Result<StaffDto>.Ok(mappedResult);
        }


        public async Task<Result<StaffDto>> GetMyProfileAsync()
        {
            var userId = _currentuser.UserId;
            var spec = new StaffSpecification(userId);
            var staff = await _unitOfWork.GetRepository<Staff, int>().GetByIdAsync(spec);
            if (staff == null)
                return Result<StaffDto>.Fail(Error.NotFound("Staff.NotFound", "Staff profile not found"));

            var mappedResult = _mapper.Map<StaffDto>(staff);
            return Result<StaffDto>.Ok(mappedResult);
        }


        public async Task<Result<bool>> UpdateMyProfileAsync(UpdateMyStaffProfileDto dto)
        {
            var userId = _currentuser.UserId;
            var staff = await _unitOfWork.GetRepository<Staff, int>().GetByIdAsync(userId);
            if (staff == null)
                return Result<bool>.Fail(Error.NotFound("Staff.NotFound", "Staff profile not found"));

            _mapper.Map(dto, staff);
            _unitOfWork.GetRepository<Staff, int>().udpate(staff);
            var saved = await _unitOfWork.SaveChangesAsync();
            if (saved <= 0)
                return Result<bool>.Fail(Error.Failure("Failed to update profile"));

            return Result<bool>.Ok(true);
        }


        public async Task<Result<bool>> CreateStaffAsync(CreateStaffDto dto)
        {

            var office = await _unitOfWork.GetRepository<Office, int>().GetByIdAsync(dto.OfficeId);
            if (office == null || !office.IsActive)
                return Result<bool>.Fail(Error.Failure("Office not found or inactive"));


            var emailexist = await identityService.CheckEmailExist(dto.Email);
            if (emailexist.value == true)
            {
                return Result<bool>.Fail(Error.Failure("Email already exists"));
            }

            var result = await identityService.CreateUserAsync(dto.Email, dto.Password, "Staff");
            if (!result.IsSuccess)
            {
                return Result<bool>.Fail(Error.Failure("Failed to create staff"));
            }


            var staff = _mapper.Map<Staff>(dto);
            staff.IdentityUserId = result.data;
            _unitOfWork.GetRepository<Staff, int>().add(staff);

            var saveResult = await _unitOfWork.SaveChangesAsync();
            if (saveResult <= 0)
            {
                await identityService.DeleteUserAsync(result.data);
                return Result<bool>.Fail(Error.Failure("Failed to create staff"));
            }

            return Result<bool>.Ok(true);
        }


        public async Task<Result<bool>> UpdateStaffAsync(int staffId, UpdateStaffDto dto)
        {
            var staff = await _unitOfWork.GetRepository<Staff, int>().GetByIdAsync(staffId);
            if (staff == null)
                return Result<bool>.Fail(Error.NotFound("Staff.NotFound", $"Staff with id {staffId} not found"));


            if (dto.OfficeId != staff.OfficeId)
            {
                var office = await _unitOfWork.GetRepository<Office, int>().GetByIdAsync(dto.OfficeId);
                if (office == null || !office.IsActive)
                    return Result<bool>.Fail(Error.Failure("Office not found or inactive"));
            }

            _mapper.Map(dto, staff);
            _unitOfWork.GetRepository<Staff, int>().udpate(staff);
            var saved = await _unitOfWork.SaveChangesAsync();
            if (saved <= 0)
                return Result<bool>.Fail(Error.Failure("Failed to update staff"));

            return Result<bool>.Ok(true);
        }

        public async Task<Result<bool>> DeleteStaffAsync(int staffId)
        {
            var staff = await _unitOfWork.GetRepository<Staff, int>().GetByIdAsync(staffId);
            if (staff == null)
                return Result<bool>.Fail(Error.NotFound("Staff.NotFound", $"Staff with id {staffId} not found"));


            var hasTimeSlots = await _unitOfWork.GetRepository<TimeSlots, int>().AnyAsync(t => t.StaffId == staffId);
            var hasAppointments = await _unitOfWork.GetRepository<StaffStudentAppointment, int>().AnyAsync(a => a.StaffId == staffId);
            var hasMeetings = await _unitOfWork.GetRepository<Meeting, int>().AnyAsync(m => m.StaffId == staffId);
            var hasFeedbacks = await _unitOfWork.GetRepository<FeedBack, int>().AnyAsync(f => f.StaffId == staffId);

            if (hasTimeSlots || hasAppointments || hasMeetings || hasFeedbacks)
                return Result<bool>.Fail(Error.Failure(
                    "Staff has related records (time slots, appointments, meetings or feedbacks). Deactivate instead of deleting"));

            var identityUserId = staff.IdentityUserId;

            _unitOfWork.GetRepository<Staff, int>().delete(staff);
            var saved = await _unitOfWork.SaveChangesAsync();
            if (saved <= 0)
                return Result<bool>.Fail(Error.Failure("Failed to delete staff"));

            await identityService.DeleteUserAsync(identityUserId);
            return Result<bool>.Ok(true);
        }
    }
}
