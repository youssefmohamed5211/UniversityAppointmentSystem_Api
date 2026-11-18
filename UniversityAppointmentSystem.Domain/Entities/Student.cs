using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Domain.Entities
{
    public class Student : User
    {
        public string Nationality { get; set; } = default!;
        public decimal GPA { get; set; }
        public string AcademicLevel { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }

        public ICollection<StudentSubmission> StudentSubmissions { get; set; } = new List<StudentSubmission>();
        public ICollection<StaffStudentAppointment> Appointments { get; set; } = new HashSet<StaffStudentAppointment>();

        public ICollection<FeedBack> Feedbacks { get; set; } = new HashSet<FeedBack>();

        public ICollection<MeetingAttendee> MeetingAttendances { get; set; } = new HashSet<MeetingAttendee>();
    }
}
