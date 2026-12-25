using API.Data;
using API.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API.Dtos;
using AutoMapper;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController(CfdbContext _context, IMapper _mapper) : ControllerBase
    {
        [HttpGet("getAll")]
        public IActionResult GetStudents()
        {
            var data = _context.Students.Include(e => e.Department).ToList();
            var students=_mapper.Map<List<StudentDto>>(data);

            return Ok(students);
        }
    }
}
