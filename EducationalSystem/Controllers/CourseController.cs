using EducationalSystem.Data;
using EducationalSystem.DTOs.Course;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EducationalSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController(ApplicationDbContext dbContext) : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<CourseResponseDTO>> Get()
        {
            var courses = dbContext.Courses.AsNoTracking().Select(c => new CourseResponseDTO
            {
                Id = c.Id,
                Title = c.Title,
                CreatedAt = c.CreatedAt
            }).ToList();

            return Ok(courses);
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            var course = dbContext.Courses
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CourseResponseDTO
                {
                    Id = c.Id,
                    Title = c.Title,
                    CreatedAt = c.CreatedAt
                })
                .FirstOrDefault();

            if (course is null)
                return NotFound();

            return Ok(course);
        }

        [HttpPost]
        public IActionResult Post([FromBody] CourseCreateDTO dto)
        {
            var course = new Course
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                CreatedAt = DateTime.UtcNow
            };

            dbContext.Courses.Add(course);
            dbContext.SaveChanges();

            return CreatedAtAction(nameof(Get), new { id = course.Id }, new CourseResponseDTO
            {
                Id = course.Id,
                Title = course.Title,
                CreatedAt = course.CreatedAt
            });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var course = dbContext.Courses.Find(id);

            if(course is null)
                return NotFound();

            dbContext.Courses.Remove(course);
            dbContext.SaveChanges();

            return NoContent();
        }
    }
}
