using Jayati_8_Oct.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Jayati_8_Oct.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        // GET: api/employee
        [HttpGet]
        public IActionResult GetAllEmployees() => Ok(EmployeeData.Employees);

        // GET: api/employee/{id}
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = EmployeeData.Employees.FirstOrDefault(e => e.Id == id);
            return employee == null ? NotFound() : Ok(employee);
        }

        // GET: api/employee/department/IT
        [HttpGet("department/{dept}")]
        public IActionResult GetEmployeesByDept(string dept)
        {
            var employees = EmployeeData.Employees.Where(e => e.Department == dept).ToList();
            return Ok(employees);
        }

        // POST: api/employee
        [HttpPost]
        public IActionResult AddEmployee([FromBody] Employee employee)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            EmployeeData.Employees.Add(employee);
            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, employee);
        }

        // PUT: api/employee/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, [FromBody] Employee updatedEmp)
        {
            var emp = EmployeeData.Employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();

            emp.Name = updatedEmp.Name;
            emp.Department = updatedEmp.Department;
            emp.Mobile = updatedEmp.Mobile;
            emp.Email = updatedEmp.Email;

            return Ok(emp);
        }

        // PATCH: api/employee/email/{id}
        [HttpPatch("email/{id}")]
        public IActionResult UpdateEmployeeEmail(int id, [FromQuery] string email)
        {
            var emp = EmployeeData.Employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();

            emp.Email = email;
            return Ok(emp);
        }

        // DELETE: api/employee/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var emp = EmployeeData.Employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();

            EmployeeData.Employees.Remove(emp);
            return Ok();
        }

        // HEAD: api/employee/headcheck
        [HttpHead("headcheck")]
        public IActionResult HeadCheck()
        {
            Response.Headers.Add("X-Custom-Header", "EmployeeAPI");
            return Ok();
        }

        // OPTIONS: api/employee/options
        [HttpOptions("options")]
        public IActionResult Options()
        {
            Response.Headers.Add("Allow", "GET,POST,PUT,PATCH,DELETE,HEAD,OPTIONS");
            return Ok();
        }
    }
}

//using Microsoft.AspNetCore.Mvc;
//using EmployeeAPI.Models;
//using EmployeeAPI.Data;
