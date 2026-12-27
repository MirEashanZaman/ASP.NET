using API.Data;
using API.Data.Entities;
using API.Dtos;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeAutoMapperController(
        CfdbContext _context,
        IMapper _mapper) : ControllerBase
    {
        [HttpGet("getAll")]
        public IActionResult GetEmployees()
        {
            var data = _context.Employees
                .Include(e => e.Department)
                .ToList();

            var employees = _mapper.Map<List<EmployeeDto>>(data);

            return Ok(employees);
        }

        [HttpGet("getById/{id:int}")]
        public IActionResult GetById(int id)
        {
            var employee = _context.Employees
                .Include(e => e.Department)
                .FirstOrDefault(e => e.EmployeeId == id);

            if (employee == null)
                return NotFound("Employee not found");

            var employeeDto = _mapper.Map<EmployeeDto>(employee);

            return Ok(employeeDto);
        }
    }
}