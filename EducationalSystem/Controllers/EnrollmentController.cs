using EducationalSystem.Data;
using EducationalSystem.DTOs.Enrollment;
using Microsoft.AspNetCore.Mvc;

namespace EducationalSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentController(ApplicationDbContext dbContext) : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<EnrollmentResponseDTO>> Get()
        {
            var enrollments = dbContext.Enrollments
                .Select(e => new EnrollmentResponseDTO
                {
                    Id = e.Id,
                    StudentId = e.StudentId,
                    StudentName = e.Student.Name,
                    CourseId = e.CourseId,
                    CourseTitle = e.Course.Title,
                    Status = e.Status,
                    EnrollmentDate = e.EnrollmentDate,
                })
                .ToList();

            return Ok(enrollments);
        }

        [HttpPost]
        public IActionResult Post([FromBody] EnrollmentCreateDTO dto)
        {
            var studentExists = dbContext.Students.FirstOrDefault(s => s.Id == dto.StudentId);
            var courseExists = dbContext.Courses.FirstOrDefault(c => c.Id == dto.CourseId);

            if (studentExists is null || courseExists is null)
                return BadRequest("Student or Course not found.");

            // Evita matrícula duplicada
            var alreadyEnrolled = dbContext.Enrollments.Any(e =>
                e.StudentId == dto.StudentId &&
                e.CourseId == dto.CourseId);

            if (alreadyEnrolled)
                return BadRequest("Student already enrolled in this course.");

            var enrollment = new Enrollment
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                EnrollmentDate = DateTime.UtcNow
            };

            dbContext.Enrollments.Add(enrollment);
            dbContext.SaveChanges();

            return CreatedAtAction(nameof(Get),
                new { id = enrollment.Id },
                new EnrollmentResponseDTO
                {
                    Id = enrollment.Id,
                    StudentId = enrollment.StudentId,
                    StudentName = enrollment.Student.Name,
                    CourseId = enrollment.CourseId,
                    CourseTitle = enrollment.Course.Title,
                    EnrollmentDate = enrollment.EnrollmentDate,
                    Status = enrollment.Status
                });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var enrollment = dbContext.Enrollments.Find(id);

            if(enrollment is null)
                return NotFound();

            dbContext.Enrollments.Remove(enrollment);
            dbContext.SaveChanges();
            return NoContent();
        }
    }
}
