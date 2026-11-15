using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
        // GET: /api/students
        // returns all students as JSON
        [HttpGet]
        public ActionResult<List<Student>> GetAllStudents()
        {
            // retrieve all students from shared data
            List<Student> students = StudentData.Students;

            // return HTTP 200 OK with the student list
            return Ok(students);
        }

        // GET: /api/students/{nim}
        // returns a student based on NIM
        [HttpGet("{nim}")]
        public ActionResult<Student> GetStudentByNIM(string nim)
        {
            // search for a matching student
            Student? student = StudentData.Students.FirstOrDefault(s => s.NIM == nim);

            // return HTTP 404 if no student is found
            if (student == null)
            {
                return NotFound(
                        new { message = "Student not found" } 
                    );
            }

            // return HTTP 200 with student information
            return Ok(student);
        }
    }
}
