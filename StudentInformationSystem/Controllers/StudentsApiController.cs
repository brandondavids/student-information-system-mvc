using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentInformationSystem.Data;
using StudentInformationSystem.Models;

namespace StudentInformationSystem.Controllers
{
    // indicates that this controller provides API endpoints
    [ApiController]

    // defines the base URL for this API
    [Route("api/students")]
    public class StudentsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public StudentsApiController(ApplicationDbContext db) => _db = db;

        // GET: /api/students
        // returns all students as JSON
        [HttpGet]
        public async Task<ActionResult<List<Student>>> GetAllStudents()
        {
            // retrieve all students from the database
            var students = await _db.Students.AsNoTracking()
                .OrderBy(s => s.NIM).ToListAsync();

            // return HTTP 200 OK with the student list
            return Ok(students);
        }

        // GET: /api/students/{nim}
        // returns a student based on NIM
        [HttpGet("{nim}")]
        public async Task<ActionResult<Student>> GetStudentByNim(string nim)
        {
            // retrieve the student with the specified NIM
            var student = await _db.Students.AsNoTracking()
                .FirstOrDefaultAsync(s => s.NIM == nim);

            // if not found, return HTTP 404 Not Found
            return student is null
                ? NotFound(new { message = $"Student not found." })
                : Ok(student); // otherwise, return HTTP 200 OK with the student
        }
    }
}
