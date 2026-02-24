using EducationalSystem.Data;
using EducationalSystem.DTOs.Grade;
using Microsoft.AspNetCore.Mvc;

namespace EducationalSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GradeController(ApplicationDbContext dbContext) : ControllerBase
    {
        [HttpPost]
        public IActionResult Post(GradeCreateDTO dto)
        {
            var enrollmentExists = dbContext.Enrollments
            .Any(e => e.Id == dto.EnrollmentId);

            if (!enrollmentExists)
                return BadRequest("Enrollment not found.");

            var grade = new Grade
            {
                Id = Guid.NewGuid(),
                Score = dto.Score,
                EnrollmentId = dto.EnrollmentId
            };

            dbContext.Grades.Add(grade);
            dbContext.SaveChanges();

            return Ok(grade);
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id) 
        { 
            var grade = dbContext.Grades
                .Where(g => g.Id == id)
                .Select(g => new GradeResponseDTO
                {
                    Id = g.Id,
                    Score = g.Score,
                    EnrollmentId = g.EnrollmentId,
                    StudentId = g.Enrollment.StudentId,
                    StudentName = g.Enrollment.Student.Name,
                    CourseId = g.Enrollment.CourseId,
                    CourseTitle = g.Enrollment.Course.Title
                })
                .FirstOrDefault();

            if (grade is null)
                return NotFound();

            return Ok(grade);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var grade = dbContext.Grades.Find(id);

            if(grade is null)
                return NotFound();

            dbContext.Grades.Remove(grade);
            dbContext.SaveChanges();
            
            return NoContent();
        }
    }
}
