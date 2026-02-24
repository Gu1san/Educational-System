namespace EducationalSystem.Data
{
    public class Grade
    {
        public Guid Id { get; set; }
        public double Score { get; set; }
        public Guid EnrollmentId { get; set; }
        public Enrollment Enrollment { get; set; }
    }
}
