namespace EducationalSystem.Data
{
    public class Enrollment
    {
        public Guid Id { get; set; }

        public Guid StudentId { get; set; }
        public Student Student { get; set; }

        public Guid CourseId { get; set; }
        public Course Course { get; set; }

        public ICollection<Grade> Grades { get; set; } = [];

        public DateTime EnrollmentDate { get; set; }
        public string Status { get; set; }
    }
}
