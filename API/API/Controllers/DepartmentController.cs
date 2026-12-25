using API.Data;
using API.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController(CfdbContext _context) : ControllerBase
    {
        [HttpGet("getAll")]
        public IActionResult GetDepartments()
        {
            var departments = _context.Departments.ToList();
            return Ok(departments);
        }

        [HttpGet("getById/{id:int}")]
        public IActionResult GetById(int id)
        {
            var department = _context.Departments.Find(id);

            if (department == null)
            {
                return NotFound("Department not found");
            }
            else
            {
                return Ok(department);
            }
        }

        [HttpPost ("save")]
        public IActionResult SaveDepartment(Department model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (model.Id == 0)
            {
                _context.Departments.Add(model);
            }
            else
            {
                _context.Departments.Update(model);
            }

            _context.SaveChanges();

            return Ok(model);
        }

        [HttpDelete("delete/{id:int}")]
        public IActionResult DeleteDepartment(int id)
        {
            var department = _context.Departments.Find(id);
            if (department == null)
            {
                return NotFound("Department not found");
            }
            _context.Departments.Remove(department);
            _context.SaveChanges();
            return Ok("Department deleted successfully");
        }
    }
}
