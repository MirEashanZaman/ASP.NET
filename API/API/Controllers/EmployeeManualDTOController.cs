using API.Data;
using API.Data.Entities;
using API.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeManualDTOController(
        CfdbContext _context) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetEmployees()
        {
            var data = _context.Employees
                .Include(e => e.Department)
                .ToList();

            var employees = new List<EmployeeManualDto>();

            foreach (var employee in data)
            {
                var dto = new EmployeeManualDto
                {
                    EmployeeId = employee.EmployeeId,
                    FullName = employee.FullName,
                    Designation = employee.Designation,
                    Salary = employee.Salary,
                    DepartmentId = employee.DepartmentId,
                    DepartmentName = employee.Department.Title
                };

                employees.Add(dto);
            }

            return Ok(employees);
        }

        [HttpPost("Save")]
        public IActionResult Save(EmployeeSaveDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (model.EmployeeId == 0)
            {
                var employee = new Employee
                {
                    FullName = model.FullName,
                    Designation = model.Designation,
                    Salary = model.Salary,
                    DepartmentId = model.DepartmentId
                };

                _context.Employees.Add(employee);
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
    }
}
