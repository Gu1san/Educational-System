using EducationalSystem.Data;
using EducationalSystem.DTOs.Student;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EducationalSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController(ApplicationDbContext dbContext) : ControllerBase
    {
        [HttpGet]
        [Route("students")]
        public IActionResult Get()
        {
            var students = dbContext.Students.AsNoTracking().ToList();
            return Ok(students);
        }

        [HttpGet]
        [Route("students/{id}")]
        public IActionResult Get(Guid id)
        {
            var student = dbContext.Students
                .AsNoTracking()
                .Where(s => s.Id == id)
                .Select(s => new StudentResponseDTO { Id = s.Id, Name = s.Name}) //Id, Name no lugar de * 
                .FirstOrDefault();

            if (student is null)
                return NotFound();

            return Ok(student);
        }

        [HttpPost]
        [Route("students")]
        public IActionResult Post([FromBody] StudentCreateDTO dto)
        {
            var student = new Student
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Email = dto.Email,
                CreatedAt = DateTime.UtcNow
            };

            dbContext.Students.Add(student);
            dbContext.SaveChanges();

            return CreatedAtAction(nameof(Get), new { id = student.Id }, new StudentResponseDTO
            {
                Id = student.Id,
                Name = student.Name,
            });
        }

        [HttpPut]
        [Route("students/{id}")]
        public IActionResult Put(Guid id, [FromBody] Student updatedStudent)
        {
            var student = GetStudentById(id);

            if (student is null)
                return NotFound();

            student.Name = updatedStudent.Name;
            student.Email = updatedStudent.Email;
            dbContext.SaveChanges();
            return NoContent();
        }

        [HttpDelete]
        [Route("students/{id}")]
        public IActionResult Delete(Guid id)
        {
            var student = GetStudentById(id);

            if (student is null)
                return NotFound();

            dbContext.Students.Remove(student);
            dbContext.SaveChanges();
            return NoContent();
        }

        private Student? GetStudentById(Guid id)
        {
            return dbContext.Students.Find(id);
        }
    }
}
