using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.StaffDTOs;
using UniversityAppointmentSystem.Application.DTOs.TimeSlotDtos;
using UniversityAppointmentSystem.Application.Specification;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Service
{
    public class TimeSlotService : ITimeSlotService
    {
        private readonly IUnitOfWork _unitofwork;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService currentUserService;
        public TimeSlotService(IUnitOfWork unitofwork, IMapper mapper, ICurrentUserService currentUserService)
        {
            _unitofwork = unitofwork;
            _mapper = mapper;
            this.currentUserService = currentUserService;
        }
        public async Task<Result<IReadOnlyList<TimeSlotDto>>> GetAllTimeSlotsAsync(TimeSlotQueryParam param)
        {
            var spec = new TimeSlotSpecification(param);
            var AllTimeSlots =await _unitofwork.GetRepository<TimeSlots,int>().GetAllAsync(spec);
            var mappedTimeSlots = _mapper.Map<IReadOnlyList<TimeSlotDto>>(AllTimeSlots);
            return Result<IReadOnlyList<TimeSlotDto>>.Ok(mappedTimeSlots);
        }

        public async Task<Result<bool>> CreateTimeSlot(CreateTimeSlotDto dto)
        {
            var currentStaff = currentUserService.UserId;
            var staff =await _unitofwork.GetRepository<Staff, int>().GetByIdAsync(currentStaff);
            if(staff == null || !staff.IsActive)
            {
                return Result<bool>.Fail(Error.Failure("Your are not active Staff To create a time slot"));
            }
            var staffoffice = staff.OfficeId; 
            if (dto.StartTime >= dto.EndTime)
                return Result<bool>.Fail(Error.Failure("Start time should be less than EndTime"));
            if (dto.MaxCapacity <= 0)
                return Result<bool>.Fail(Error.Failure("Capacity should be in range [1,100] students"));
            var overlap = await _unitofwork.GetRepository<TimeSlots, int>().AnyAsync(x =>
                x.StaffId == currentStaff &&
                x.Day == dto.Day &&
                x.IsActive &&
                dto.StartTime < x.EndTime &&
                dto.EndTime > x.StartTime);
            if (overlap)
                return Result<bool>.Fail(Error.Failure("This time overlaps with another time slot you already have on this day"));
            // A deleted slot at the same day and start time is switched on again
            var deleted = (await _unitofwork.GetRepository<TimeSlots, int>()
                    .GetAllAsync(new TimeSlotSpecification(currentStaff, dto.Day, dto.StartTime)))
                .FirstOrDefault();
            if (deleted != null)
            {
                deleted.EndTime = dto.EndTime;
                deleted.MaxCapacity = dto.MaxCapacity;
                deleted.OfficeId = staffoffice;
                deleted.IsActive = true;
                _unitofwork.GetRepository<TimeSlots, int>().udpate(deleted);
                return await _unitofwork.SaveChangesAsync() > 0
                    ? Result<bool>.Ok(true)
                    : Result<bool>.Fail(Error.Failure("Failed to add time slot"));
            }

            var mappedTimeSlot = _mapper.Map<TimeSlots>(dto);
            mappedTimeSlot.StaffId = currentStaff;
            mappedTimeSlot.OfficeId = staffoffice;
            _unitofwork.GetRepository<TimeSlots, int>().add(mappedTimeSlot);
            int rows = await _unitofwork.SaveChangesAsync();
            return rows > 0 ? Result<bool>.Ok(true) : Result<bool>.Fail(Error.Failure("Failed to add time slot"));
        }


        public async Task<Result<IReadOnlyList<TimeSlotDto>>> GetMyCurrentTimeSlotsAsync(TimeSlotQueryParam param)
        {
            var StaffId = currentUserService.UserId;
            var spec = new StaffSpecification(StaffId);
            var staff =await _unitofwork.GetRepository<Staff, int>().GetByIdAsync(spec);
            if (staff == null)
                return Result<IReadOnlyList<TimeSlotDto>>.Fail(Error.Failure("Field to retrive Staff"));
            param.StaffId = StaffId;
            var TimeSlotspec = new TimeSlotSpecification(param);
            var timeslots =await  _unitofwork.GetRepository<TimeSlots, int>().GetAllAsync(TimeSlotspec);
            var mappedTimeSlots = _mapper.Map<IReadOnlyList<TimeSlotDto>>(timeslots);
            return Result<IReadOnlyList<TimeSlotDto>>.Ok(mappedTimeSlots);
        }
        public async Task<Result<bool>> DeleteTimeSlot(int TimeSlotId)
        {
            var timeSlot = await _unitofwork.GetRepository<TimeSlots, int>().GetByIdAsync(TimeSlotId);
            if (timeSlot == null)
                return Result<bool>.Fail(Error.NotFound("TimeSlot.NotFound", "Time slot not found"));

            if (currentUserService.Role != "Admin" && timeSlot.StaffId != currentUserService.UserId)
                return Result<bool>.Fail(Error.Failure("You can only delete your own time slots"));

            timeSlot.IsActive = false;
            _unitofwork.GetRepository<TimeSlots, int>().udpate(timeSlot);
            int rows = await _unitofwork.SaveChangesAsync();

            return rows > 0 ? Result<bool>.Ok(true) : Result<bool>.Fail(Error.Failure("Failed to delete time slot"));
        }

        public async Task<Result<bool>> UpdateTimeSlotAsyncc(int TimeSlotId, UpdateTimeSlotDto dto)
        {
            var timeSlot = await _unitofwork.GetRepository<TimeSlots, int>().GetByIdAsync(TimeSlotId);
            if (timeSlot == null)
                return Result<bool>.Fail(Error.NotFound("TimeSlot.NotFound", $"Time slot with id {TimeSlotId} not found"));

            
            if (currentUserService.Role != "Admin" && timeSlot.StaffId != currentUserService.UserId)
                return Result<bool>.Fail(Error.Failure("You can only update your own time slots"));

            if (dto.StartTime >= dto.EndTime)
                return Result<bool>.Fail(Error.Failure("Start time should be less than end time"));

            if (dto.MaxCapacity <= 0)
                return Result<bool>.Fail(Error.Failure("Capacity should be in range [1,100] students"));

            var overlap = await _unitofwork.GetRepository<TimeSlots, int>().AnyAsync(x =>
                x.Id != TimeSlotId &&
                x.StaffId == timeSlot.StaffId &&
                x.Day == dto.Day &&
                x.IsActive &&
                dto.StartTime < x.EndTime &&
                dto.EndTime > x.StartTime);
            if (overlap)
                return Result<bool>.Fail(Error.Failure("This time overlaps with another time slot"));

            var sameStart = await _unitofwork.GetRepository<TimeSlots, int>().AnyAsync(x =>
                x.Id != TimeSlotId &&
                x.StaffId == timeSlot.StaffId &&
                x.Day == dto.Day &&
                x.StartTime == dto.StartTime);
            if (sameStart)
                return Result<bool>.Fail(Error.Failure("A deleted slot already uses this day and start time. Create a new slot to restore it."));

            _mapper.Map(dto, timeSlot);
            _unitofwork.GetRepository<TimeSlots, int>().udpate(timeSlot);
            int rows = await _unitofwork.SaveChangesAsync();

            return rows > 0
                ? Result<bool>.Ok(true)
                : Result<bool>.Fail(Error.Failure("Failed to update time slot"));
        }
    }
}
