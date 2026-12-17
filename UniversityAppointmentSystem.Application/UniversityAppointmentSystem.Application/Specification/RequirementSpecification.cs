using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Specification
{
    public class RequirementSpecification:BaseSpecification<Requirment,int>
    {
        public RequirementSpecification(int requirementId)
        {
            AddCondition(r => r.Id == requirementId);
            Addinclude(r => r.Meeting);
        }

        // ليستة: لاجتماع معين، أو لدكتور، أو لطالب
        public RequirementSpecification(int? meetingId, int? staffId, int? studentId)
        {
            AddCondition(r =>
                (!meetingId.HasValue || r.MeetingId == meetingId.Value) &&
                (!staffId.HasValue || r.Meeting.StaffId == staffId.Value) &&
                (!studentId.HasValue || r.Meeting.Attendees.Any(a => a.StudentId == studentId.Value)));

            Addinclude(r => r.Meeting);
            Orderby(r => r.DueDate);
        }
}
}
