using CfExp.CF;
using Microsoft.AspNetCore.Mvc;

namespace CfExp.Controllers
{
    public class DepartmentController(CFDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var departments = _context.Departments.OrderBy(e=>e.CourseCount).ToList();
            return View(departments);
        }
    }
}
