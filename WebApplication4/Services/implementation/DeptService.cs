using EmployeeManagement.Models;
using WebApplication4.Models;
using WebApplication4.Services.Contract;

namespace EmployeeManagement.Services.implementation
{
    public class DeptService : ContractCrudOperation<Department>
    {
        private readonly EmployeeContext _employeeContext;
        public DeptService(EmployeeContext employeeContext)
        {
            _employeeContext = employeeContext;
            
        }
        public Department Create(Department department)
        {
            if (department is not null)
            {
                _employeeContext.Departments.Add(department);
                Save();
                return department;
            }
            return null!;
        }
        public Department Read(int id)
        {
            if (id is not -1 && id is not 0)
            {
                Department department = _employeeContext.Departments.FirstOrDefault(department => department.DeptId == id)!;
                return department;
            }
            return null!;
        }

        public Department Update(int id, Department department)
        {
            if (id is not -1 && id is not 0 && department is not null)
            {
                Department departmentFromDb = _employeeContext.Departments.FirstOrDefault(department => department.DeptId == id)!;
                if (departmentFromDb != null)
                {
                    departmentFromDb.Name = department.Name;
                    departmentFromDb.Capacity = department.Capacity;
                    departmentFromDb.Employees = department.Employees;
                    Save(); return department;
                }
                
            }
            return null!;
        }
        public Department Delete(int id)
        {
            if (id is not -1 && id is not 0)
            {
                Department department = _employeeContext.Departments.FirstOrDefault(department => department.DeptId == id)!;
                if (department != null)
                {
                    _employeeContext.Departments.Remove(department);
                    Save(); return department;
                
                }
            }
            return null!;
        }

        public void DeleteAll()
        {
            _employeeContext.Departments.RemoveRange(GetAll());
        }

        public List<Department> GetAll()
        {
            return _employeeContext.Departments.ToList();
        }

       
        public void Save()
        {
            _employeeContext.SaveChanges();
        }

      
    }
}
