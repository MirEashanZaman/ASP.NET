
using API.Data;
using API.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController(CfdbContext _context) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetEmployees()
        {
            var employees = _context.Employees
                .Include(e => e.Department)
                .ToList();

            return Ok(employees);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var employee = _context.Employees
                .Include(e => e.Department)
                .FirstOrDefault(e => e.EmployeeId == id);

            if (employee == null)
                return NotFound("Employee not found");

            return Ok(employee);
        }

        [HttpPost("Save")]
        public IActionResult SaveEmployee(Employee model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (model.EmployeeId == 0)
            {
                _context.Employees.Add(model);
            }
            else
            {
                var employee = _context.Employees
                    .Find(model.EmployeeId);

                if (employee == null)
                    return NotFound("Employee not found");

                employee.FullName = model.FullName;
                employee.Designation = model.Designation;
                employee.Salary = model.Salary;
                employee.DepartmentId = model.DepartmentId;
                employee.UpdatedAt = DateTime.UtcNow;
            }

            _context.SaveChanges();

            return Ok(model);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteEmployee(int id)
        {
            var employee = _context.Employees.Find(id);

            if (employee == null)
                return NotFound("Employee not found");

            _context.Employees.Remove(employee);
            _context.SaveChanges();

            return Ok("Employee deleted successfully");
        }
    }
}
