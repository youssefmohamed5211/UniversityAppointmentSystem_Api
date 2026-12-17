using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using UniversityAppointmentSystem.Application.Contracts;
using UniversityAppointmentSystem.Application.Contracts.CacheContracts;
using UniversityAppointmentSystem.Application.Service;
using UniversityAppointmentSystem.Application.Service.CacheServices;

namespace UniversityAppointmentSystem.Application.Extenstions
{
    public static class ApplicationServiceRegistiration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(c => { }, typeof(ApplicationServiceRegistiration).Assembly);
            services.AddScoped<IDepartmentService, DepartmentServices>();
            services.AddScoped<ISlotReservationService, SlotReservationService>();
            services.AddScoped<IOfficeService, OfficeService>();
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<IStaffService, StaffService>();
            services.AddScoped<ITimeSlotService, TimeSlotService>();
            services.AddScoped<INotificationRecipientService, NotificationRecipientService>();
            services.AddScoped<IAnnouncementService, AnnouncmentService>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<IFeedbackService, FeedBackService>();
            services.AddScoped<IMeetingService, MeetingService>();
            services.AddScoped<IRequirementService, RequirementService>();
            services.AddScoped<ISubmissionService, SubmissionService>();
            

            return services;
        }
    }
}
