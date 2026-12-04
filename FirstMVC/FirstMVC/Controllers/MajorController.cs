using FirstMVC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstMVC.Controllers
{
    public class MajorController(FirstMvcContext _context) : Controller
    {
        public IActionResult Index()
        {
            var majors = _context.Majors.Where(e => e.PerCreditFee > 5500).ToList();
            return View(majors);
        }

        public IActionResult DifferentResults ()
        {
           var major = _context.Majors.AsNoTracking().FirstOrDefault(e=>e.Id==1);
            if (major != null)
            {
                major.TotalCredit = major.TotalCredit+5;
            }

            var dept = _context.Departments.FirstOrDefault(e => e.Id == 1);
            if (dept != null)
            {
                dept.Title="Test 1";
            }

            _context.SaveChanges();
            return Json("Success");
        }
    }
}
