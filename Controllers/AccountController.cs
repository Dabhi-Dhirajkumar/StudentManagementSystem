using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace StudentManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Register Page
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // Save Register
        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check email already exists
                var user = _context.Users
                    .FirstOrDefault(x => x.Email == model.Email);

                if (user != null)
                {
                    ViewBag.Message = "Email already exists.";
                    return View(model);
                }

                User newUser = new User()
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Password = model.Password,
                    Role = "User"
                };

                _context.Users.Add(newUser);
                _context.SaveChanges();

                return RedirectToAction("Login");
            }

            return View(model);
        }

        // Login Page
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Login
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = _context.Users.FirstOrDefault(x =>
                x.Email == model.Email &&
                x.Password == model.Password);

            if (user == null)
            {
                ViewBag.Message = "Invalid Email or Password";
                return View(model);
            }

            // Store Session
            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("Role", user.Role);

            // Redirect after successful login
            return RedirectToAction("Index", "Students");
        }

        // Logout
        public async Task<IActionResult> Logout()
        {

            HttpContext.Session.Clear();

            return RedirectToAction("Login","Account");
        }
    }
}