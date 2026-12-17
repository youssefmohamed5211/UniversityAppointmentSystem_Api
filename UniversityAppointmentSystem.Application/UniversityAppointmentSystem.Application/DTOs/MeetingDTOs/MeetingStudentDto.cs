namespace UniversityAppointmentSystem.Application.DTOs.MeetingDTOs
{
    // A student that a staff member can invite
    public class MeetingStudentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string AcademicLevel { get; set; } = default!;
    }
}
