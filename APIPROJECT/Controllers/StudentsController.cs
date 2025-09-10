using APIPROJECT.Data;
using APIPROJECT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APIPROJECT.DTOs;


namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbcontext _context;

        public StudentsController(ApplicationDbcontext context)
        {
            _context = context;
        }

        // GET: api/students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents()
        {
            var students = await _context.Students
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    FatherName = s.FatherName,
                    Gender = s.Gender,
                    Email = s.Email,
                    Address = s.Address
                })
                .ToListAsync();

            return Ok(students);
        }

        // GET: api/students/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return NotFound();

            var dto = new StudentDto
            {
                Id = student.Id,
                Name = student.Name,
                FatherName = student.FatherName,
                Gender = student.Gender,
                Email = student.Email,
                Address = student.Address
            };

            return Ok(dto);
        }

        // POST: api/students
        [HttpPost]
        public async Task<ActionResult<StudentDto>> PostStudent(StudentCreateDto dto)
        {
            var student = new Student
            {
                Name = dto.Name,
                FatherName = dto.FatherName,
                Gender = dto.Gender,
                Email = dto.Email,
                Address = dto.Address
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            var createdDto = new StudentDto
            {
                Id = student.Id,
                Name = student.Name,
                FatherName = student.FatherName,
                Gender = student.Gender,
                Email = student.Email,
                Address = student.Address
            };

            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, createdDto);
        }

        // PUT: api/students/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStudent(int id, StudentUpdateDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            student.Name = dto.Name;
            student.FatherName = dto.FatherName;
            student.Gender = dto.Gender;
            student.Email = dto.Email;
            student.Address = dto.Address;

            _context.Entry(student).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/students/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        [HttpGet("email/{email}")]
        public async Task<ActionResult<StudentDto>> GetStudentByEmail(string email)
        {
            var student = await _context.Students
                .Where(s => s.Email.ToLower() == email.ToLower())
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Email = s.Email,
                    Gender = s.Gender,
                    Address = s.Address,
                    FatherName = s.FatherName
                })
                .FirstOrDefaultAsync();

            if (student == null)
                return NotFound();

            return student;
        }

    }
}
