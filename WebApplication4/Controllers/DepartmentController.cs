using EmployeeManagement.DTO;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Models;
using WebApplication4.Services.Contract;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly ContractCrudOperation<Department> _contractCrudOperation;
        private readonly EmployeeContext _employeeContext;

        public DepartmentController(ContractCrudOperation<Department> contractCrudOperation,EmployeeContext employeeContext)
        {
            _contractCrudOperation = contractCrudOperation;
            _employeeContext = employeeContext;
        }

        [HttpPost]
        public IActionResult Add(DepartmentDTO departmentDTO)
        {
            if (departmentDTO != null)
            {
                Department department = new Department();
                department.Name = departmentDTO.Name;
                department.Capacity = departmentDTO.Capacity;
                _contractCrudOperation.Create(department);
                return Created();
            }
            return BadRequest("invalid department");
        }

        [HttpGet]
        public IActionResult GetDepartment(int id)
        {
            if (id is not 0 && id is not -1)
            {
                return Ok( _contractCrudOperation.Read(id));
            }
            return BadRequest("Invalid ID");
        }
        [HttpGet("Emps")]
        public ActionResult<List<CustomDTO>> DeptEmpName()
        {
           List<Department> departments =  _employeeContext.Departments.Include(dept => dept.Employees).ToList();
            List<CustomDTO> customDTOs = new();
            foreach (var item in departments)
            {
                CustomDTO customDTO = new CustomDTO();
                customDTO.DepartmentName = item.Name;
                foreach (var item1 in item.Employees)
                {
                    customDTO.EmployeeNames.Add(item1.Name);
                    
                }
                customDTOs.Add(customDTO);
            }
            return Ok(customDTOs);
        }

    }
}
