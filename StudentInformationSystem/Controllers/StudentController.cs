using Microsoft.AspNetCore.Mvc;
using StudentInformationSystem.Data;
using StudentInformationSystem.Models;

namespace StudentInformationSystem.Controllers
{
    // handles requests for student web pages
    public class StudentController : Controller
    {
        // displays the first student's profile
        public IActionResult Profile()
        {
            // retrieve the first student from shared data
            Student student = StudentData.Students[0];

            // send the Student object to the Razor View
            return View(student);
        }
    }
}
