using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentResults.Data;
using StudentResults.Models;

namespace StudentResults.Controllers
{
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public StudentsController(ApplicationDbContext db) => _db = db;

        // GET: Students
        public async Task<IActionResult> Index()
        {
            var students = await _db.Students.AsNoTracking().ToListAsync();
            return View(students);
        }

        // GET: Create
        public IActionResult Create()
        {
            if (!AccountController.IsAdmin(HttpContext)) return RedirectToAction("Login","Account");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (!AccountController.IsAdmin(HttpContext)) return RedirectToAction("Login","Account");
            if (ModelState.IsValid)
            {
                _db.Add(student);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            if (!AccountController.IsAdmin(HttpContext)) return RedirectToAction("Login","Account");
            var student = await _db.Students.FindAsync(id);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (!AccountController.IsAdmin(HttpContext)) return RedirectToAction("Login","Account");
            if (id != student.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                _db.Entry(student).State = EntityState.Modified;
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Details
        public async Task<IActionResult> Details(int id)
        {
            var student = await _db.Students
                .Include(s => s.Results).ThenInclude(r => r.Course)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return NotFound();

            // Simple GPA calculation
            ViewBag.GPA = student.Results.Any() 
                ? student.Results.Average(r => r.Marks) / 10.0 
                : 0.0;

            return View(student);
        }

        // GET: Delete
        public async Task<IActionResult> Delete(int id)
        {
            if (!AccountController.IsAdmin(HttpContext)) return RedirectToAction("Login","Account");
            var student = await _db.Students.FindAsync(id);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
{
    if (!AccountController.IsAdmin(HttpContext))
        return RedirectToAction("Login", "Account");

    var student = await _db.Students.FindAsync(id);
    if (student != null)
    {
        _db.Students.Remove(student);
        await _db.SaveChangesAsync();
    }
    return RedirectToAction(nameof(Index));
}
        public async Task<IActionResult> Transcript(int id)
{
    var student = await _db.Students
        .Include(s => s.Results)
            .ThenInclude(r => r.Course)
        .FirstOrDefaultAsync(s => s.Id == id);

    if (student == null) return NotFound();

    ViewBag.GPA = student.Results != null && student.Results.Any()
        ? student.Results.Average(r => r.Marks) / 10.0
        : 0.0;

    return View(student); // Renders Views/Students/Transcript.cshtml
}

    }
}
