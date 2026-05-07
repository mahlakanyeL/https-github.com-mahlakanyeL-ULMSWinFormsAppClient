namespace ULMSWinFormsApp.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public string Semester { get; set; } = string.Empty;
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
    }
}
