using BAL.Interface;
using BAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployee _employee;

        public EmployeeController(IEmployee employee)
        {
            _employee = employee;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var employees = _employee.GetAllEmployees();
            return Ok(employees);
        }
        [HttpPost]
        public IActionResult AddEmployee(Employees employee)
        {
            _employee.AddEmployee(employee);
            return Ok();
        }
        [HttpGet]
        [Route("{id}")]
        public IActionResult GetById(int id)
        {
            var employee = _employee.GetById(id);
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        [HttpPut]
        [Route("{id}")]
        public IActionResult Edit(int id, Employees employee)
        {
            var updatedEmployee = _employee.Edit(id, employee);
            if (updatedEmployee == null)
            {
                return NotFound();
            }
            return Ok(updatedEmployee);
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult Delete(int id)
        {
            _employee.DeleteEmployee(id);
            return Ok();
        }
    }
}
