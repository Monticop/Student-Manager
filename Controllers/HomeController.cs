using Microsoft.AspNetCore.Mvc;
using CampusLink.Models;
using CampusLink.Services;

namespace CampusLink.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStudentService _studentService;

        public HomeController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public IActionResult Index()
        {
            ViewBag.StudentCount = _studentService.GetStudentCount();
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
    }
}