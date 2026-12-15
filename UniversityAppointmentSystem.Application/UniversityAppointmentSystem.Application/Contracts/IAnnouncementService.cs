using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.Common;
using UniversityAppointmentSystem.Application.DTOs.AnnouncmentDTOs;

namespace UniversityAppointmentSystem.Application.Contracts
{
    public interface IAnnouncementService
    {
        Task<Result<IReadOnlyList<AnnouncmentDTo>>> GetAllAnnouncementsAsync(AnnouncementQueryParam param);
        Task<Result<IReadOnlyList<AnnouncmentDTo>>> GetMyAnnouncementsAsync(AnnouncementQueryParam param);
        Task<Result<AnnouncmentDTo>> GetAnnouncementByIdAsync(int announcementId);
        Task<Result<bool>> CreateAnnouncementAsync(CreateAnnouncementDto dto);
        Task<Result<bool>> UpdateAnnouncementAsync(int announcementId, UpdateAnnouncementDto dto);
        Task<Result<bool>> DeleteAnnouncementAsync(int announcementId);
    }
}
