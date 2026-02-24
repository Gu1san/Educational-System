namespace EducationalSystem.DTOs.Enrollment
{
    public class EnrollmentResponseDTO
    {
        public Guid Id { get; set; }

        public Guid StudentId { get; set; }
        public string StudentName { get; set; }

        public Guid CourseId { get; set; }
        public string CourseTitle { get; set; }

        public string Status { get; set; }
        public DateTime EnrollmentDate { get; set; }
    }
}
