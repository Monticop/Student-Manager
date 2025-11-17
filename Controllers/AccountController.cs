using Microsoft.AspNetCore.Mvc;
using CampusLink.Services;
using CampusLink.Models;

namespace CampusLink.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        public IActionResult Login()
        {
            if (_authService.IsLoggedIn())
            {
                return RedirectToAction("Index", "Students");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (_authService.ValidateLogin(username, password))
            {
                return RedirectToAction("Index", "Students");
            }

            ViewBag.ErrorMessage = "Invalid username or password";
            return View();
        }

        public IActionResult Logout()
        {
            _authService.Logout();
            return RedirectToAction("Index", "Home");
        }
    }
}