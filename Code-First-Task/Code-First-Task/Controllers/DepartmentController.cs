using Code_First_Task.CF;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Code_First_Task.Controllers
{
    public class DepartmentController(CodeFirstTaskDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var departments = _context.Departments.Include(d => d.Employees).OrderBy(e => e.CourseCount).ToList();

            return View(departments);
        }
    }
}