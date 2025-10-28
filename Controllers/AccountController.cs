using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using StudentResults.Models;

namespace StudentResults.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _config;
        private const string SessionKey = "IsAdmin";

        public AccountController(IConfiguration config) => _config = config;

        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var admin = _config.GetSection("AdminUser");
            if (username == admin["Username"] && password == admin["Password"])
            {
                HttpContext.Session.SetString(SessionKey, "true");
                return RedirectToAction("Index", "Home");
            }
            ViewBag.Error = "Invalid credentials";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove(SessionKey);
            return RedirectToAction("Login");
        }

        public static bool IsAdmin(HttpContext http)
        {
            return http.Session.GetString(SessionKey) == "true";
        }
    }
}
