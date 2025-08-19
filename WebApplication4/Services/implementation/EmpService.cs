using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WebApplication4.Models;
using WebApplication4.Services.Contract;

namespace WebApplication4.Services.implementation
{
    public class EmpService : ContractCrudOperation<Employee>
    {
        EmployeeContext _employeeContext;
        public EmpService(EmployeeContext employeeContext )
        {
            _employeeContext = employeeContext;
            
        }

        public Employee Create(Employee employee)
        {
            if(employee is not null)
            {
                _employeeContext.Employees.Add(employee);
                Save();
                return employee;
            }
            return null!;
        }
        public Employee Update(int id, Employee employee)
        {
            if (id is not 0 || id is not -1)
            {
                Employee employeeFromDB = _employeeContext.Employees.FirstOrDefault(employee => employee.EmpId == id)!;
                if (employeeFromDB != null)
                {
                    employeeFromDB.EmpId = id;
                    employeeFromDB.phoneNumber = employee.phoneNumber;
                    employeeFromDB.Email = employee.Email;
                    employeeFromDB.Name = employee.Name;
                    Save();
                    return employee;
                }
                return null!;

            }
            return null!;
        }

        public Employee Delete(int id)
        {
            Employee employee = _employeeContext.Employees.FirstOrDefault(employee => employee.EmpId==id)!;
            if (employee is not null)
            {
                _employeeContext.Employees.Remove(employee);
                Save();
                return employee;
            }
            return null!;
        }

        public Employee Read(int id)
        {
            Employee employee = _employeeContext.Employees.FirstOrDefault(employee => employee.EmpId == id)!;
            if(employee is not null)
            {
                return employee;
            }
            return null!;
        }
        public List<Employee> GetAll()
        {
            return _employeeContext.Employees.ToList();
        }
        public void DeleteAll()
        {
            _employeeContext.Employees.RemoveRange(GetAll());
            Save();
        }

        public void Save()
        {
            _employeeContext.SaveChanges();
        }
<<<<<<< HEAD
<<<<<<< HEAD
=======
=======
>>>>>>> f018a7800619d80f731e33a3a357bb9ae6eaa8e1
        public void Test()
        {
            
        }
<<<<<<< HEAD
>>>>>>> f018a7800619d80f731e33a3a357bb9ae6eaa8e1
=======
>>>>>>> f018a7800619d80f731e33a3a357bb9ae6eaa8e1
       
    }
}
