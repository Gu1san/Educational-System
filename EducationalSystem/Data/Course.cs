namespace EducationalSystem.Data
{
    public class Course
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; } = [];
        public DateTime CreatedAt { get; set; }
    }
}
