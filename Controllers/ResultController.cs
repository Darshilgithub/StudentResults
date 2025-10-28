using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentResults.Data;
using StudentResults.Models;
using StudentResults.ViewModels;

namespace StudentResults.Controllers
{
    public class ResultsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ResultsController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var results = await _db.Results
                .Include(r => r.Student)
                .Include(r => r.Course)
                .AsNoTracking().ToListAsync();
            return View(results);
        }

        public async Task<IActionResult> Create()
        {
            if (!AccountController.IsAdmin(HttpContext)) return RedirectToAction("Login","Account");
            var vm = new ResultCreateViewModel
            {
                Students = await _db.Students.AsNoTracking().ToListAsync(),
                Courses = await _db.Courses.AsNoTracking().ToListAsync()
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ResultCreateViewModel vm)
        {
            if (!AccountController.IsAdmin(HttpContext)) return RedirectToAction("Login","Account");
            if (ModelState.IsValid)
            {
                var exists = await _db.Results.AnyAsync(r => r.StudentId == vm.Result.StudentId && r.CourseId == vm.Result.CourseId);
                if (exists)
                {
                    ModelState.AddModelError("", "Result for this student and course already exists.");
                }
                else
                {
                    _db.Results.Add(vm.Result);
                    await _db.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            vm.Students = await _db.Students.AsNoTracking().ToListAsync();
            vm.Courses = await _db.Courses.AsNoTracking().ToListAsync();
            return View(vm);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!AccountController.IsAdmin(HttpContext)) return RedirectToAction("Login","Account");
            var result = await _db.Results.FindAsync(id);
            if (result == null) return NotFound();
            var vm = new ResultCreateViewModel
            {
                Result = result,
                Students = await _db.Students.ToListAsync(),
                Courses = await _db.Courses.ToListAsync()
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ResultCreateViewModel vm)
        {
            if (!AccountController.IsAdmin(HttpContext)) return RedirectToAction("Login","Account");
            if (id != vm.Result.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                _db.Entry(vm.Result).State = EntityState.Modified;
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            vm.Students = await _db.Students.ToListAsync();
            vm.Courses = await _db.Courses.ToListAsync();
            return View(vm);
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!AccountController.IsAdmin(HttpContext)) return RedirectToAction("Login","Account");
            var result = await _db.Results.Include(r => r.Student).Include(r => r.Course).FirstOrDefaultAsync(r => r.Id == id);
            if (result == null) return NotFound();
            return View(result);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!AccountController.IsAdmin(HttpContext)) return RedirectToAction("Login","Account");
            var result = await _db.Results.FindAsync(id);
            if (result != null)
            {
                _db.Results.Remove(result);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Transcript(int studentId)
        {
            var student = await _db.Students
                .Include(s => s.Results).ThenInclude(r => r.Course)
                .FirstOrDefaultAsync(s => s.Id == studentId);

            if (student == null) return NotFound();

            // compute GPA-like metric (simple weighted average)
            var results = student.Results ?? new List<Result>();
            double totalPoints = 0;
            int totalCredits = 0;
            foreach (var r in results)
            {
                int gradePoints = GetGradePoint(r.Marks);
                totalPoints += gradePoints * (r.Course?.Credits ?? 0);
                totalCredits += (r.Course?.Credits ?? 0);
            }

            double gpa = totalCredits == 0 ? 0 : Math.Round(totalPoints / totalCredits, 2);

            ViewBag.GPA = gpa;
            return View(student);
        }

        private int GetGradePoint(int marks)
        {
            if (marks >= 90) return 10;
            if (marks >= 80) return 9;
            if (marks >= 70) return 8;
            if (marks >= 60) return 7;
            if (marks >= 50) return 6;
            return 0;
        }
    }
}
