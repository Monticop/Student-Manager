using Microsoft.AspNetCore.Mvc;
using CampusLink.Models;
using CampusLink.Services;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace CampusLink.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly IAuthService _authService;

        public StudentsController(IStudentService studentService, IAuthService authService)
        {
            _studentService = studentService;
            _authService = authService;
        }

        // Check if user is logged in before each action
        private IActionResult CheckAuthentication()
        {
            if (!_authService.IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }
            return null;
        }

        public IActionResult Index()
        {
            var authResult = CheckAuthentication();
            if (authResult != null) return authResult;

            var students = _studentService.GetAllStudents();
            ViewBag.StudentCount = students.Count;
            return View(students);
        }

        public IActionResult Create()
        {
            var authResult = CheckAuthentication();
            if (authResult != null) return authResult;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            var authResult = CheckAuthentication();
            if (authResult != null) return authResult;

            if (ModelState.IsValid)
            {
                _studentService.AddStudent(student);
                TempData["SuccessMessage"] = $"Student {student.Name} registered successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        public IActionResult Edit(string id)
        {
            var authResult = CheckAuthentication();
            if (authResult != null) return authResult;

            var student = _studentService.GetStudentById(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(string id, Student student)
        {
            var authResult = CheckAuthentication();
            if (authResult != null) return authResult;

            if (ModelState.IsValid)
            {
                _studentService.UpdateStudent(student);
                TempData["SuccessMessage"] = $"Student {student.Name} updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        public IActionResult Delete(string id)
        {
            var authResult = CheckAuthentication();
            if (authResult != null) return authResult;

            var student = _studentService.GetStudentById(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string id)
        {
            var authResult = CheckAuthentication();
            if (authResult != null) return authResult;

            var student = _studentService.GetStudentById(id);
            if (student != null)
            {
                _studentService.DeleteStudent(id);
                TempData["SuccessMessage"] = "Student deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(string id)
        {
            var authResult = CheckAuthentication();
            if (authResult != null) return authResult;

            var student = _studentService.GetStudentById(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
    }
}