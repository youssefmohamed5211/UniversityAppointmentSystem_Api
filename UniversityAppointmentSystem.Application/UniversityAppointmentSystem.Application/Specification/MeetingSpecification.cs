using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.DTOs.MeetingDTOs;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Specification
{
    public class MeetingSpecification:BaseSpecification<Meeting,int>
    {
        public MeetingSpecification(MeetingQueryParam param)
        {
            AddCondition(m =>
            (!param.StaffId.HasValue || m.StaffId == param.StaffId.Value) &&
            (!param.StudentId.HasValue || m.Attendees.Any(a => a.StudentId == param.StudentId.Value)) &&
            (!param.CourseId.HasValue || m.CourseId == param.CourseId.Value) &&
            (!param.FromDate.HasValue || m.StartTime >= param.FromDate.Value.Date)) ;
     


            Addinclude(m => m.Staff);
            Addinclude(m => m.Office!);
            Addinclude(m => m.Course!);
            Addinclude(m => m.Attendees);
            Addinclude(m => m.Requirements);

        }
        public MeetingSpecification(int meetingid)
        {
            AddCondition(m => m.Id == meetingid);
            Addinclude(m => m.Requirements);
            Addinclude(m => m.Staff);
            Addinclude(m => m.Office!);
            Addinclude(m => m.Course!);
            Addinclude(m => m.Attendees);
           
        }
    }
}
