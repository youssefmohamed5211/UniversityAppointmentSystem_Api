using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Specification
{
    public class SubmissionSpecfication:BaseSpecification<StudentSubmission,int>
    {
        public SubmissionSpecfication(int submissionId)
        {
            AddCondition(s => s.Id == submissionId);
            Addinclude(s => s.Requirement.Meeting);
            Addinclude(s => s.Student);
        }

        // ليستة: لواجب معين، أو لطالب معين، أو الاتنين
        public SubmissionSpecfication(int? requirementId, int? studentId)
        {
            AddCondition(s =>
                (!requirementId.HasValue || s.RequirementId == requirementId.Value) &&
                (!studentId.HasValue || s.StudentId == studentId.Value));

            Addinclude(s => s.Requirement);
            Addinclude(s => s.Student);
            OrderbyDesc(s => s.SubmissionDate!);
        }
    }
}
