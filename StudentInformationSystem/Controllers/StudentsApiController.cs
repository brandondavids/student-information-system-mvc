using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using StudentInformationSystem.Data;
using StudentInformationSystem.Dtos;
using StudentInformationSystem.Models;

namespace StudentInformationSystem.Controllers;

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
    public async Task<ActionResult<List<Student>>> GetAll()
    {
        return Ok(await _db.Students.AsNoTracking()
            .OrderBy(s => s.NIM).ToListAsync());
    }

    // GET: /api/students/{nim}
    // returns a student based on NIM
    [HttpGet("{nim}")]
    public async Task<ActionResult<Student>> GetByNim(string nim)
    {
        // retrieve the student with the specified NIM
        var student = await _db.Students.AsNoTracking()
            .FirstOrDefaultAsync(s => s.NIM == nim);

        // if not found, return HTTP 404 Not Found
        return student is null
            ? NotFound(new { message = $"Student not found." })
            : Ok(student); // otherwise, return HTTP 200 OK with the student
    }

    // POST: /api/students
    // creates a new student
    [HttpPost]
    public async Task<ActionResult<Student>> Create(StudentWriteRequest request)
    {
        if (await _db.Students.AnyAsync(s => s.NIM == request.NIM))
            return Conflict(new { message = "NIM already exists." });

        var student = new Student
        {
            NIM = request.NIM,
            Name = request.Name,
            Major = request.Major,
            Semester = request.Semester,
            GPA = request.GPA
        };

        _db.Students.Add(student);
        try
        {
            await _db.SaveChangesAsync();

        }
        catch (DbUpdateException ex) when (IsDuplicateKey(ex))
        {
            return Conflict(new { message = "NIM already exists." });
        }

        return CreatedAtAction(nameof(GetByNim), new { nim = student.NIM }, student);
    }

    // PUT: /api/students/{nim}
    // updates an existing student
    [HttpPut("{nim}")]
    public async Task<IActionResult> Update(string nim, StudentWriteRequest request)
    {
        if (nim != request.NIM)
            return BadRequest(new { message = "Route NIM must match body NIM." });

        var student = await _db.Students
            .FirstOrDefaultAsync(s => s.NIM == nim);
        if (student is null)
            return NotFound(new { message = "Student not found." });

        student.Name = request.Name;
        student.Major = request.Major;
        student.Semester = request.Semester;
        student.GPA = request.GPA;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: /api/students/{nim}
    // deletes a student based on NIM
    [HttpDelete("{nim}")]
    public async Task<IActionResult> Delete(string nim)
    {
        var student = await _db.Students
            .FirstOrDefaultAsync(s => s.NIM == nim);
        if (student is null)
            return NotFound(new { message = "Student not found." });

        _db.Students.Remove(student);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static bool IsDuplicateKey(DbUpdateException ex) =>
        ex.InnerException is MySqlException mysqlEx &&
        mysqlEx.Number == 1062; // MySQL error code for duplicate entry
}
