using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.MeetingDTOs;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Service
{
    public class MeetingService : IMeetingService
    {
        private readonly IUnitOfWork unitOfWork;

        private readonly ICurrentUserService currentUserService;
        private readonly IMapper mapper;
        public MeetingService(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.mapper = mapper;
        }

        public Task<Result<bool>> AddAttendeesAsync(int meetingId, AddAttendeeDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<Result<bool>> CreateMeetingAsync(CreateMeetingDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<Result<bool>> DeleteMeetingAsync(int meetingId)
        {
            throw new NotImplementedException();
        }

        public async Task<Result<IReadOnlyList<MeetingDto>>> GetAllMeetingsAsync(MeetingQueryParam param)
        {
            var meetings = await unitOfWork.GetRepository<Meeting, int>().GetAllAsync();
            var mapped = mapper.Map<List<MeetingDto>>(meetings);
            return Result<IReadOnlyList<MeetingDto>>.Ok(mapped);
        }

        public Task<Result<MeetingDto>> GetMeetingByIdAsync(int meetingId)
        {
            throw new NotImplementedException();
        }

        public Task<Result<IReadOnlyList<MeetingDto>>> GetMyMeetingsAsync(MeetingQueryParam param)
        {
            throw new NotImplementedException();
        }

        public Task<Result<bool>> RemoveAttendeeAsync(int meetingId, int studentId)
        {
            throw new NotImplementedException();
        }
    }
}
