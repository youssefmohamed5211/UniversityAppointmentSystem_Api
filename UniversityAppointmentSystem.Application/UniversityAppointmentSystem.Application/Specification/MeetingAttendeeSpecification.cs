using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Specification
{
    public class MeetingAttendeeSpecification:BaseSpecification<MeetingAttendee,int>
    {
        public MeetingAttendeeSpecification(int meetingId)
        {
            AddCondition(a => a.MeetingId == meetingId);
            Addinclude(a => a.Student);
        }
    }
}
