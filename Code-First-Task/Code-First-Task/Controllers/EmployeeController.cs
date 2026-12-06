using Code_First_Task.CF;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Code_First_Task.Controllers
{
    public class EmployeeController(CodeFirstTaskDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var employees = _context.Employees.Include(e => e.Department).ToList();

            return View(employees);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.DepartmentList = new SelectList(_context.Departments.ToList(), "Id", "Title");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            ModelState.Remove("Department");

            if (!ModelState.IsValid)
            {
                ViewBag.DepartmentList = new SelectList(_context.Departments.ToList(), "Id", "Title", employee.DepartmentId);
                return View(employee);
            }

            _context.Employees.Add(employee);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}