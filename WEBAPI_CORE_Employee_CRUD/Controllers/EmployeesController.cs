using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WEBAPI_CORE_Employee_CRUD.Models;
using WEBAPI_CORE_Employee_CRUD.Repositories;

namespace WEBAPI_CORE_Employee_CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _repo;
        public EmployeesController(IEmployeeRepository repo)
        {
            _repo = repo;
        }
        [HttpGet("{id:int}")]
        public IActionResult GetEmployeeById([FromRoute] int id)
        {
            var emp = _repo.GetEmployeeById(id);
            if(emp == null)
            {
                return NotFound();
            }
            return Ok(emp);
        }
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            return Ok(_repo.GetAllEmployees());
        }
        [HttpGet("by-dept")]
        public IActionResult GetEmployeesByDept([FromQuery] string dept)
        {
            IEnumerable<Employee> employees = _repo.GetEmployeesByDept(dept);
            if (!employees.Any())
            {
                return NotFound();
            }
            return Ok(employees);
        }
        [HttpPost]
        public IActionResult AddEmployee([FromBody] Employee employee)
        {
            _repo.AddEmployee(employee);
            return Ok();
        }
        [HttpPut("{id:int}")]
        public IActionResult UpdateEmployee([FromRoute] int id,[FromBody] Employee employee)
        {
            var emp = _repo.GetEmployeeById(id);
            if(emp == null)
            {
                return NotFound();
            }
            _repo.UpdateEmployee(id, employee);
            return NoContent();
        }
        [HttpDelete("{id:int}")]
        public IActionResult DeleteEmployee([FromRoute] int id)
        {
            var emp = _repo.GetEmployeeById(id);
            if (emp == null)
            {
                return NotFound();
            }
            _repo.DeleteEmployee(id);
            return NoContent();
        }
        
        [HttpPatch("{id:int}/email")]
        public IActionResult UpdateEmployeeEmail([FromRoute] int id, [FromQuery] string email)
        {
            var emp = _repo.GetEmployeeById(id);
            if (emp == null)
                return NotFound();

            _repo.UpdateEmployeeEmail(id, email);
            return NoContent();
        }


    }
}
