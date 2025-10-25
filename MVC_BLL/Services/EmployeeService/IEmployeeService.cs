using MVC_BLL.Dtos.DepartmentDtos;
using MVC_BLL.Dtos.EmployeeDtos;
using MVC_DAL.Models.Department;
using MVC_DAL.Models.Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_BLL.Services.EmployeeService
{
    public interface IEmployeeService
    {
        public IEnumerable<EmployeeDto> GetAllEmployees();
        public EmployeeDetailsDto GetEmployeeById(int id);
        public int AddEmployee(CreatedEmployeeDto dto);
        public int UpdateEmployee(UpdateEmployeeDto dto);
        public Employee DeleteEmployee(int? id);
    }
}
