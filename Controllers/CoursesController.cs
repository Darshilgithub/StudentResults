using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentResults.Data;
using StudentResults.Models;

namespace StudentResults.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public CoursesController(ApplicationDbContext db) => _db = db;

        // GET: Courses
        public async Task<IActionResult> Index()
        {
            var courses = await _db.Courses.AsNoTracking().ToListAsync();
            return View(courses);
        }
    }
}
