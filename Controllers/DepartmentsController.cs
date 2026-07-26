using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display All Departments
        public IActionResult Index()
        {
            var departments = _context.Departments.ToList();

            return View(departments);
        }

        // Create Page
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Save Department
        [HttpPost]
        public IActionResult Create(Department department)
        {
            if (ModelState.IsValid)
            {
                _context.Departments.Add(department);

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(department);
        }

        // Edit Page
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var department = _context.Departments.Find(id);

            if (department == null)
            {
                return NotFound();
            }

            return View(department);
        }

        // Update Department
        [HttpPost]
        public IActionResult Edit(Department department)
        {
            if (ModelState.IsValid)
            {
                _context.Departments.Update(department);

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(department);
        }

        // Delete Page
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var department = _context.Departments.Find(id);

            if (department == null)
            {
                return NotFound();
            }

            return View(department);
        }

        // Delete Department
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var department = _context.Departments.Find(id);

            if (department != null)
            {
                _context.Departments.Remove(department);

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}