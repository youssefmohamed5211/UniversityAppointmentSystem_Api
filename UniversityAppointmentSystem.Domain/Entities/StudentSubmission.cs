using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Common;
using UniversityAppointmentSystem.Domain.Entities.Enums;

namespace UniversityAppointmentSystem.Domain.Entities
{
    public class StudentSubmission : BaseEntity<int>
    {

        // 1. Foreign Key للطالب (نوعه int متطابق مع جدول Student)
        public int StudentId { get; set; }
        public Student Student { get; set; } = default!;

        // 2. Foreign Key للـ Requirement (الواجب المطلوب تسليمه)
        public int RequirementId { get; set; }
        public Requirment Requirement { get; set; } = default!;

        public DateTime? SubmissionDate { get; set; }          // وقت رفع الحل
        public string? FilePath { get; set; }                  // مسار أو لينك الملف (PDF / Zip)

        public Requirment_status Status { get; set; }          // حالة التسليم (Pending, Approved, etc.)


        //hna doctor byrag3 altaslem w ydy grade and feedback
        public decimal? Grade { get; set; }
        public string? Feedback { get; set; }
    }
}
