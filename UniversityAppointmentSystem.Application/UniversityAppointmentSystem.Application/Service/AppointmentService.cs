using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.AppointmentDTOs;
using UniversityAppointmentSystem.Application.Specification;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities;
using UniversityAppointmentSystem.Domain.Entities.Enums;

namespace UniversityAppointmentSystem.Application.Service
{
    public class AppointmentService : IAppointmentService
    {
        private readonly INotificationRecipientService notificationService;
        private readonly IUnitOfWork _unitOfWork;


        private readonly IMapper mapper;
        private readonly ICurrentUserService currentUserService;
        public AppointmentService(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService, INotificationRecipientService notificationService)
        {
            _unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.currentUserService = currentUserService;
            this.notificationService = notificationService;
        }
        public async Task<Result<bool>> BookAppointmentAsync(BookAppointmentDto dto)
        {
            var studentId = currentUserService.UserId;

            // 1. الـ slot موجود وشغال؟
            var slot = await _unitOfWork.GetRepository<TimeSlots, int>().GetByIdAsync(dto.TimeSlotId);
            if (slot == null || !slot.IsActive)
                return Result<bool>.Fail(Error.Failure("Time slot not found or not available"));

            // 2. الدكتور شغال؟
            var staff = await _unitOfWork.GetRepository<Staff, int>().GetByIdAsync(slot.StaffId);
            if (staff == null || !staff.IsActive)
                return Result<bool>.Fail(Error.Failure("Staff member is not available"));

            // 3. التاريخ نفس يوم الـ slot؟
            var date = dto.AppointmentDate.Date;
            if (date.DayOfWeek != slot.Day)
                return Result<bool>.Fail(Error.Failure($"This time slot is only available on {slot.Day}"));

  
            var appointmentStart = date + slot.StartTime;
            if (appointmentStart <= DateTime.Now)
                return Result<bool>.Fail(Error.Failure("Cannot book an appointment in the past"));

            var appointmentRepo = _unitOfWork.GetRepository<StaffStudentAppointment, int>();
            var cancelled = StaffStudentAppointmentstatus.Cancelled;

            var alreadyBooked = await appointmentRepo.AnyAsync(a =>
                a.StudentId == studentId &&
                a.TimeSlotId == slot.Id &&
                a.AppointmentDate.Date == date &&
                a.Status != cancelled);
            if (alreadyBooked)
                return Result<bool>.Fail(Error.Failure("You already booked this time slot on this date"));

            // 6. فيه مكان؟ هات الحجوزات الفعالة في اليوم ده وعدّها
            var spec = new AppointmentSpecification(slot.Id, date);
            var bookings = await appointmentRepo.GetAllAsync(spec);
            var bookedCount = bookings.Count();

            if (bookedCount >= slot.MaxCapacity)
                return Result<bool>.Fail(Error.Failure("This time slot is fully booked on this date"));

            // 7. اعمل الميعاد
            var appointment = new StaffStudentAppointment
            {
                StudentId = studentId,
                StaffId = slot.StaffId,
                TimeSlotId = slot.Id,
                AppointmentDate = appointmentStart,
                Status = StaffStudentAppointmentstatus.Pending
            };
            appointmentRepo.add(appointment);
            var rows = await _unitOfWork.SaveChangesAsync();
            if (rows <= 0)
                return Result<bool>.Fail(Error.Failure("Failed to book the appointment"));

            // 8. إشعار للدكتور
            await notificationService.SendAsync(
                new[] { slot.StaffId },
                "New Appointment Request",
                $"You have a new appointment request on {appointmentStart:MMM dd} at {appointmentStart:HH:mm}.",
                studentId);

            return Result<bool>.Ok(true);
        }
        public async Task<Result<IReadOnlyList<AppointmentDto>>> GetMyAppointmentsAsync(AppointmentQueryParam param)
        {
 
            if (currentUserService.Role == "Student")
                param.StudentId = currentUserService.UserId;
            else if (currentUserService.Role == "Staff")
                param.StaffId = currentUserService.UserId;

            var appointments = await _unitOfWork.GetRepository<StaffStudentAppointment, int>()
                                                .GetAllAsync(new AppointmentSpecification(param));

            var mapped = mapper.Map<List<AppointmentDto>>(appointments);
            return Result<IReadOnlyList<AppointmentDto>>.Ok(mapped);
        }
        public async Task<Result<IReadOnlyList<AppointmentDto>>> GetAllAppointmentsAsync(AppointmentQueryParam param)
        {
            var appointments = await _unitOfWork.GetRepository<StaffStudentAppointment, int>()
                                                .GetAllAsync(new AppointmentSpecification(param));

            var mapped = mapper.Map<List<AppointmentDto>>(appointments);
            return Result<IReadOnlyList<AppointmentDto>>.Ok(mapped);
        }

        public async Task<Result<AppointmentDto>> GetAppointmentByIdAsync(int appointmentId)
        {
            var appointment = await _unitOfWork.GetRepository<StaffStudentAppointment, int>()
                                               .GetByIdAsync(new AppointmentSpecification(appointmentId));
            if (appointment == null)
                return Result<AppointmentDto>.Fail(Error.NotFound("Appointment.NotFound", "Appointment not found"));

            bool isAdmin = currentUserService.Role == "Admin";
            bool isStudent = appointment.StudentId == currentUserService.UserId;
            bool isStaff = appointment.StaffId == currentUserService.UserId;

            if (!isAdmin && !isStudent && !isStaff)
                return Result<AppointmentDto>.Fail(Error.NotFound("Appointment.NotFound", "Appointment not found"));

            return Result<AppointmentDto>.Ok(mapper.Map<AppointmentDto>(appointment));
        }

        public async Task<Result<bool>> ApproveAppointmentAsync(int appointmentId)
        {
            var appointment = await _unitOfWork.GetRepository<StaffStudentAppointment, int>().GetByIdAsync(appointmentId);
            if (appointment == null)
                return Result<bool>.Fail(Error.NotFound("Appointment.NotFound", "Appointment not found"));

            if (currentUserService.Role != "Admin" && appointment.StaffId != currentUserService.UserId)
                return Result<bool>.Fail(Error.Failure("You can only approve your own appointments"));

            if (appointment.Status != StaffStudentAppointmentstatus.Pending)
                return Result<bool>.Fail(Error.Failure("Only pending appointments can be approved"));

            appointment.Status = StaffStudentAppointmentstatus.Approved;
            _unitOfWork.GetRepository<StaffStudentAppointment, int>().udpate(appointment);
            var rows = await _unitOfWork.SaveChangesAsync();
            if (rows <= 0)
                return Result<bool>.Fail(Error.Failure("Failed to approve the appointment"));

            await notificationService.SendAsync(
                new[] { appointment.StudentId },
                "Appointment Approved",
                $"Your appointment on {appointment.AppointmentDate:MMM dd} at {appointment.AppointmentDate:HH:mm} was approved.",
                appointment.StaffId);

            return Result<bool>.Ok(true);
        }


        public async Task<Result<bool>> RejectAppointmentAsync(int appointmentId)
        {
            var appointment = await _unitOfWork.GetRepository<StaffStudentAppointment, int>().GetByIdAsync(appointmentId);
            if (appointment == null)
                return Result<bool>.Fail(Error.NotFound("Appointment.NotFound", "Appointment not found"));

            if (currentUserService.Role != "Admin" && appointment.StaffId != currentUserService.UserId)
                return Result<bool>.Fail(Error.Failure("You can only reject your own appointments"));

            if (appointment.Status != StaffStudentAppointmentstatus.Pending)
                return Result<bool>.Fail(Error.Failure("Only pending appointments can be rejected"));

            appointment.Status = StaffStudentAppointmentstatus.Cancelled;
            _unitOfWork.GetRepository<StaffStudentAppointment, int>().udpate(appointment);
            var rows = await _unitOfWork.SaveChangesAsync();
            if (rows <= 0)
                return Result<bool>.Fail(Error.Failure("Failed to reject the appointment"));

            await notificationService.SendAsync(
                new[] { appointment.StudentId },
                "Appointment Rejected",
                $"Your appointment request on {appointment.AppointmentDate:MMM dd} at {appointment.AppointmentDate:HH:mm} was rejected.",
                appointment.StaffId);

            return Result<bool>.Ok(true);
        }


        public async Task<Result<bool>> CancelAppointmentAsync(int appointmentId)
        {
            var appointment = await _unitOfWork.GetRepository<StaffStudentAppointment, int>().GetByIdAsync(appointmentId);
            if (appointment == null)
                return Result<bool>.Fail(Error.NotFound("Appointment.NotFound", "Appointment not found"));

            var userId = currentUserService.UserId;
            bool isStudent = appointment.StudentId == userId;
            bool isStaff = appointment.StaffId == userId;
            bool isAdmin = currentUserService.Role == "Admin";

            if (!isStudent && !isStaff && !isAdmin)
                return Result<bool>.Fail(Error.NotFound("Appointment.NotFound", "Appointment not found"));

            if (appointment.Status == StaffStudentAppointmentstatus.Cancelled)
                return Result<bool>.Fail(Error.Failure("Appointment is already cancelled"));

            if (appointment.AppointmentDate <= DateTime.Now)
                return Result<bool>.Fail(Error.Failure("Cannot cancel an appointment that already started"));

            appointment.Status = StaffStudentAppointmentstatus.Cancelled;
            _unitOfWork.GetRepository<StaffStudentAppointment, int>().udpate(appointment);
            var rows = await _unitOfWork.SaveChangesAsync();
            if (rows <= 0)
                return Result<bool>.Fail(Error.Failure("Failed to cancel the appointment"));

            // ابعت إشعار للطرف التاني
            var receiverId = isStudent ? appointment.StaffId : appointment.StudentId;
            await notificationService.SendAsync(
                new[] { receiverId },
                "Appointment Cancelled",
                $"The appointment on {appointment.AppointmentDate:MMM dd} at {appointment.AppointmentDate:HH:mm} was cancelled.",
                userId);

            return Result<bool>.Ok(true);
        }

    }
}
