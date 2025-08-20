using System.ComponentModel.DataAnnotations;
using WebApplication4.Models;

namespace EmployeeManagement.Models
{
    public class Department
    {
        [Key]
        public int DeptId {get; set; }

        public string Name { get; set; }

        public int Capacity { get; set; }

        public List<Employee> Employees { get; set; }

    }
}
