using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication4.DTO;
using WebApplication4.Models;
using WebApplication4.Services.Contract;
using WebApplication4.Services.implementation;

namespace WebApplication4.Controllers
{
    [Route("api/[controller]")]
    
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ContractCrudOperation<Employee> _empService;
        private readonly EmployeeContext _employeeContext;

        public EmployeeController(ContractCrudOperation<Employee> empService, EmployeeContext employeeContext)
        {
            _empService = empService;
            _employeeContext = employeeContext;
        }
        [HttpPost]
        public IActionResult Create([FromBody] EmployeeDTO employeeDTO)
        {
            if (employeeDTO != null)
            {
                Employee _employee = new Employee();
                _employee.Name = employeeDTO.Name;
                _employee.phoneNumber = employeeDTO.phoneNumber;
                _employee.Email = employeeDTO.Email;
                _employee.DeptId = employeeDTO.DeptId;
                _empService.Create(_employee);
                return Created("Created Successfully", employeeDTO);
            }
            return NoContent();
        }
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Read(int id)
        {
            if (id is not -1 && id is not 0&&_empService.Read(id)!=null)
            {
                return Ok(_empService.Read(id));
            }
            return NotFound("Id is invalid");
        }
        [HttpPut]
        public IActionResult Update(int id, EmployeeDTO employeeDTO)

        {
            if (id is not -1 || id is not 0)
            {
                Employee employeeFromDB = _employeeContext.Employees.FirstOrDefault(employee => employee.EmpId == id)!;
                if (employeeFromDB is not null)
                {
                    employeeFromDB.Name = employeeDTO.Name;
                    employeeFromDB.Email = employeeDTO.Email;
                    employeeFromDB.phoneNumber = employeeDTO.phoneNumber;
                    _empService.Save();
                    return Ok(employeeFromDB);
                }
                return NotFound("Entered Data about Employee is invalid");

            }
            return NotFound("Id is invalid");
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            if (id is not -1 || id is not 0)
            {
                _empService.Delete(id);
                return NoContent();
            }
            return NotFound("Id is invalid");
        }
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            return Ok(_empService.GetAll());
        }
        [HttpDelete("DeleteAll")]
        public IActionResult Delete()
        {
            _empService.DeleteAll();
            return Ok("Delete All");
        }
    }
}
