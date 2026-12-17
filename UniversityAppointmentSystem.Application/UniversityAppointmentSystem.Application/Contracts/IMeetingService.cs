using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.DTOs.MeetingDTOs;

namespace UniversityAppointmentSystem.Application.Contracts
{
    public interface IMeetingService
    {
        Task<Result<IReadOnlyList<MeetingDto>>> GetMyMeetingsAsync(MeetingQueryParam param);

        // الأدمن
        Task<Result<IReadOnlyList<MeetingDto>>> GetAllMeetingsAsync(MeetingQueryParam param);


        Task<Result<MeetingDto>> GetMeetingByIdAsync(int meetingId);

        // الدكتور
        Task<Result<bool>> CreateMeetingAsync(CreateMeetingDto dto);
        //Task<Result<bool>> UpdateMeetingAsync(int meetingId, UpdateMeetingDto dto);
        Task<Result<bool>> DeleteMeetingAsync(int meetingId);
        Task<Result<bool>> UpdateMeetingAsync(int meetingId, CreateMeetingDto dto);
        Task<Result<IReadOnlyList<MeetingStudentDto>>> GetInvitableStudentsAsync();

        // الحضور
        Task<Result<bool>> AddAttendeesAsync(int meetingId, AddAttendeeDto dto);
        Task<Result<bool>> RemoveAttendeeAsync(int meetingId, int studentId);
    }
}
