using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Specification
{
    public class FeedbackSpecification : BaseSpecification<FeedBack, int>
    {
        // تقييمات دكتور معين، أو تقييمات طالب معين
        public FeedbackSpecification(int? staffId, int? studentId)
        {
            AddCondition(f =>
                (!staffId.HasValue || f.StaffId == staffId.Value) &&
                (!studentId.HasValue || f.StudentId == studentId.Value));

            Addinclude(f => f.Student);
            Addinclude(f => f.Staff);

            OrderbyDesc(f => f.CreatedAt);
        }
    }
}
