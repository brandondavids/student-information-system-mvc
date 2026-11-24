using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentInformationSystem.Data;

namespace StudentInformationSystem.Controllers
{
    // handles requests for student web pages
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _db;
        public StudentController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Profile(string? nim)
        {
            nim ??= "2581001";
            var student = await _db.Students.AsNoTracking()
                .FirstOrDefaultAsync(s => s.NIM == nim);
            if (student is null) return NotFound();
            return View(student);
        }
    }
}
