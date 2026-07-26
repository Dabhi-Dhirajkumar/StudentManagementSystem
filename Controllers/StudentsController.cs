using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace StudentManagementSystem.Controllers
{
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display Students
        public IActionResult Index(string search)
        {
            var students = _context.Students
                .Include(s => s.Department)
                .Include(s => s.Course)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                students = students.Where(s =>
                    s.Name.Contains(search) ||
                    s.Email.Contains(search) ||
                    s.Mobile.Contains(search) ||
                    s.Department.DepartmentName.Contains(search) ||
                    s.Course.CourseName.Contains(search));
            }

            return View(students.ToList());
        }

        // Create
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Departments = new SelectList(_context.Departments, "DepartmentId", "DepartmentName");
            ViewBag.Courses = new SelectList(_context.Courses, "CourseId", "CourseName");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(student);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departments = new SelectList(_context.Departments, "DepartmentId", "DepartmentName");
            ViewBag.Courses = new SelectList(_context.Courses, "CourseId", "CourseName");

            return View(student);
        }

        // Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = _context.Students.Find(id);

            if (student == null)
                return NotFound();

            ViewBag.Departments = new SelectList(_context.Departments, "DepartmentId", "DepartmentName", student.DepartmentId);
            ViewBag.Courses = new SelectList(_context.Courses, "CourseId", "CourseName", student.CourseId);

            return View(student);
        }

        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Update(student);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departments = new SelectList(_context.Departments, "DepartmentId", "DepartmentName", student.DepartmentId);
            ViewBag.Courses = new SelectList(_context.Courses, "CourseId", "CourseName", student.CourseId);

            return View(student);
        }

        // Delete
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var student = _context.Students
                .Include(s => s.Department)
                .Include(s => s.Course)
                .FirstOrDefault(s => s.StudentId == id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _context.Students.Find(id);

            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

        // Student Details
        public IActionResult StudentDetails()
        {
            var students = (from s in _context.Students
                            join d in _context.Departments
                                on s.DepartmentId equals d.DepartmentId
                            join c in _context.Courses
                                on s.CourseId equals c.CourseId
                            select new StudentDetailsViewModel
                            {
                                StudentId = s.StudentId,
                                Name = s.Name,
                                Email = s.Email,
                                Mobile = s.Mobile,
                                Gender = s.Gender,
                                Address = s.Address,
                                DepartmentName = d.DepartmentName,
                                CourseName = c.CourseName
                            }).ToList();

            return View(students);
        }
    }
}