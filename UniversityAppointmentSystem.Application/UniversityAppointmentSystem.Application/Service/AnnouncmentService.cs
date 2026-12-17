using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.DTOs.AnnouncmentDTOs;
using UniversityAppointmentSystem.Application.Specification;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Service
{
    public class AnnouncmentService:IAnnouncementService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IMapper _mapper;
        private readonly INotificationRecipientService notificationService;

        public AnnouncmentService(ICurrentUserService currentUserService, IUnitOfWork unitOfWork, IMapper mapper, INotificationRecipientService notificationService)
        {
            this.notificationService = notificationService;
            this.currentUserService = currentUserService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IReadOnlyList<AnnouncmentDTo>>> GetMyAnnouncementsAsync(AnnouncementQueryParam param)
        {
            param.PublisherId = currentUserService.UserId;     // إعلاناته هو بس

            var spec = new AnnouncementSpecification(param, onlyActive: false, DateTime.UtcNow);
            var announcements = await _unitOfWork.GetRepository<Announcement, int>().GetAllAsync(spec);

            var mapped = _mapper.Map<IReadOnlyList<AnnouncmentDTo>>(announcements);
            return Result<IReadOnlyList<AnnouncmentDTo>>.Ok(mapped);
        }
        public async Task<Result<IReadOnlyList<AnnouncmentDTo>>> GetAllAnnouncementsAsync(AnnouncementQueryParam param)
        {
          
            var isAdmin = currentUserService.Role == "Admin";
            var onlyActive = !(isAdmin && param.IncludeInactive == true);

            var spec = new AnnouncementSpecification(param, onlyActive, DateTime.UtcNow);
            var announcements = await _unitOfWork.GetRepository<Announcement, int>().GetAllAsync(spec);

            var mapped = _mapper.Map<IReadOnlyList<AnnouncmentDTo>>(announcements);
            return Result<IReadOnlyList<AnnouncmentDTo>>.Ok(mapped);
        }

        public async Task<Result<AnnouncmentDTo>> GetAnnouncementByIdAsync(int announcementId)
        {
            var spec = new AnnouncementSpecification(announcementId);
            var announcement = await _unitOfWork.GetRepository<Announcement, int>().GetByIdAsync(spec);
            if (announcement == null)
                return Result<AnnouncmentDTo>.Fail(Error.NotFound("Announcement.NotFound", "Announcement not found"));

            return Result<AnnouncmentDTo>.Ok(_mapper.Map<AnnouncmentDTo>(announcement));
        }




        public async Task<Result<bool>> DeleteAnnouncementAsync(int announcementId)
        {
            var announcement = await _unitOfWork.GetRepository<Announcement, int>().GetByIdAsync(announcementId);
            if (announcement == null)
                return Result<bool>.Fail(Error.NotFound("Announcement.NotFound", "Announcement not found"));

            if (currentUserService.Role != "Admin" && announcement.PublisherId != currentUserService.UserId)
                return Result<bool>.Fail(Error.Failure("You can only delete your own announcements"));

         
            _unitOfWork.GetRepository<Announcement, int>().delete(announcement);
            int rows = await _unitOfWork.SaveChangesAsync();

            return rows > 0
                ? Result<bool>.Ok(true)
                : Result<bool>.Fail(Error.Failure("Failed to delete announcement"));
        }



        public async Task<Result<bool>> CreateAnnouncementAsync(CreateAnnouncementDto dto)
        { 
        
            var departmentExists = await _unitOfWork.GetRepository<Department, int>().AnyAsync(d => d.Id == dto.DepartmentId);
            if (!departmentExists)
                return Result<bool>.Fail(Error.Failure("Department not found"));

            
            if (dto.OfficeId.HasValue)
            {
                var office = await _unitOfWork.GetRepository<Office, int>().GetByIdAsync(dto.OfficeId.Value);
                if (office == null || !office.IsActive)
                    return Result<bool>.Fail(Error.Failure("Office not found or inactive"));

                if (office.DepartmentId != dto.DepartmentId)
                    return Result<bool>.Fail(Error.Failure("Office does not belong to the selected department"));
            }

           
            if (dto.PublishedAt.HasValue && dto.ExpiredAt.HasValue && dto.ExpiredAt <= dto.PublishedAt)
                return Result<bool>.Fail(Error.Failure("Expiry date must be after publish date"));

           
            var announcement = _mapper.Map<Announcement>(dto);
            announcement.PublisherId = currentUserService.UserId;
            announcement.CreatedAt = DateTime.UtcNow;

            _unitOfWork.GetRepository<Announcement, int>().add(announcement);
            int rows = await _unitOfWork.SaveChangesAsync();

            if (rows <= 0)
                return Result<bool>.Fail(Error.Failure("Failed to create announcement"));

            // Tell every other active user. Announcements scheduled for later are not announced yet.
            var isLive = announcement.PublishedAt != null && announcement.PublishedAt <= DateTime.UtcNow
                && (announcement.ExpiredAt == null || announcement.ExpiredAt > DateTime.UtcNow);
            if (isLive)
            {
                // "User" is abstract, so read the three kinds of user one by one
                var users = new List<User>();
                users.AddRange(await _unitOfWork.GetRepository<Student, int>().GetAllAsync());
                users.AddRange(await _unitOfWork.GetRepository<Staff, int>().GetAllAsync());
                users.AddRange(await _unitOfWork.GetRepository<Adminstrator, int>().GetAllAsync());
                var receivers = users.Where(u => u.IsActive && u.Id != announcement.PublisherId).Select(u => u.Id);
                await notificationService.SendAsync(receivers, "New Announcement", announcement.Title, announcement.PublisherId);
            }

            return Result<bool>.Ok(true);
        }


        public async Task<Result<bool>> UpdateAnnouncementAsync(int announcementId, UpdateAnnouncementDto dto)
        {
            var announcement = await _unitOfWork.GetRepository<Announcement, int>().GetByIdAsync(announcementId);
            if (announcement == null)
                return Result<bool>.Fail(Error.NotFound("Announcement.NotFound", "Announcement not found"));

            
            if (currentUserService.Role != "Admin" && announcement.PublisherId != currentUserService.UserId)
                return Result<bool>.Fail(Error.Failure("You can only update your own announcements"));

           
            var departmentExists = await _unitOfWork.GetRepository<Department, int>().AnyAsync(d => d.Id == dto.DepartmentId);
            if (!departmentExists)
                return Result<bool>.Fail(Error.Failure("Department not found"));

            
            if (dto.OfficeId.HasValue)
            {
                var office = await _unitOfWork.GetRepository<Office, int>().GetByIdAsync(dto.OfficeId.Value);
                if (office == null || !office.IsActive)
                    return Result<bool>.Fail(Error.Failure("Office not found or inactive"));

                if (office.DepartmentId != dto.DepartmentId)
                    return Result<bool>.Fail(Error.Failure("Office does not belong to the selected department"));
            }

            
            if (dto.PublishedAt.HasValue && dto.ExpiredAt.HasValue && dto.ExpiredAt <= dto.PublishedAt)
                return Result<bool>.Fail(Error.Failure("Expiry date must be after publish date"));

            
            _mapper.Map(dto, announcement);
            _unitOfWork.GetRepository<Announcement, int>().udpate(announcement);
            int rows = await _unitOfWork.SaveChangesAsync();

            return rows > 0
                ? Result<bool>.Ok(true)
                : Result<bool>.Fail(Error.Failure("Failed to update announcement"));
        }

    }
}
