namespace EducationalSystem.DTOs.Grade
{
    public class GradeResponseDTO
    {
        public Guid Id { get; set; }
        public double Score { get; set; }

        public Guid EnrollmentId { get; set; }
        public Guid StudentId { get; set; }
        public string StudentName { get; set; }

        public Guid CourseId { get; set; }
        public string CourseTitle { get; set; }
    }
}
