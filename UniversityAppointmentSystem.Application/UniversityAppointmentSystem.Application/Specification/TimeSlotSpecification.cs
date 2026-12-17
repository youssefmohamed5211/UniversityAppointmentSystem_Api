using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.DTOs.TimeSlotDtos;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Specification
{
    public class TimeSlotSpecification:BaseSpecification<TimeSlots,int>
    {
        public TimeSlotSpecification(TimeSlotQueryParam param)
        {
            AddCondition(s => (!param.StaffId.HasValue || param.StaffId==s.Staff.Id));
            Addinclude(x => x.Staff.Office);
        }

        // the slot (active or deleted) that holds this staff member, day and start time
        public TimeSlotSpecification(int staffId, DayOfWeek day, TimeSpan startTime)
        {
            AddCondition(s => s.StaffId == staffId && s.Day == day && s.StartTime == startTime);
        }

        public TimeSlotSpecification(int id)
        {
            Addinclude(x => x.Staff.Office);
        }

    }
}
