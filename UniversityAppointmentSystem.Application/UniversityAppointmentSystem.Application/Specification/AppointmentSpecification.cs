using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.DTOs.AppointmentDTOs;
using UniversityAppointmentSystem.Domain.Entities;
using UniversityAppointmentSystem.Domain.Entities.Enums;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UniversityAppointmentSystem.Application.Specification
{
    public class AppointmentSpecification:BaseSpecification<StaffStudentAppointment,int>
    {
        public AppointmentSpecification(int timeSlotId, DateTime date)
        {
            var day = date.Date;
        var cancelled = StaffStudentAppointmentstatus.Cancelled;

        AddCondition(a =>

            a.TimeSlotId == timeSlotId &&

            a.AppointmentDate.Date == day &&

            a.Status != cancelled);
        }

        // 2. ليستة بفلاتر (مواعيدي / كل المواعيد)
        public AppointmentSpecification(AppointmentQueryParam param)
        {
            AddCondition(a =>
                (!param.StudentId.HasValue || a.StudentId == param.StudentId.Value) &&
                (!param.StaffId.HasValue || a.StaffId == param.StaffId.Value) &&
                (!param.Status.HasValue || a.Status == param.Status.Value) &&
                (!param.FromDate.HasValue || a.AppointmentDate >= param.FromDate.Value.Date) &&
                (!param.ToDate.HasValue || a.AppointmentDate < param.ToDate.Value.Date.AddDays(1)));

            Addinclude(a => a.Student);
            Addinclude(a => a.Staff);
            Addinclude(a => a.TimeSlot.Office);

            OrderbyDesc(a => a.AppointmentDate);
        }

        // 3. ميعاد واحد
        public AppointmentSpecification(int appointmentId)
        {
            AddCondition(a => a.Id == appointmentId);

            Addinclude(a => a.Student);
            Addinclude(a => a.Staff);
            Addinclude(a => a.TimeSlot.Office);
        }
    }
}
