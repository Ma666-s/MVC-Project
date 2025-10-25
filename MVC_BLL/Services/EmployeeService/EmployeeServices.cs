using AutoMapper;
using AutoMapper.QueryableExtensions;
using MVC_BLL.Dtos.EmployeeDtos;
using MVC_DAL.Models.Employees;
using MVC_DAL.Reposatories.EmployeeRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_BLL.Services.EmployeeService
{
    public class EmployeeServices : IEmployeeService
    {
        private readonly IEmployeeReposatory employeeReposatory;
        private readonly IMapper mapper;

        public EmployeeServices(IEmployeeReposatory employeeReposatory, IMapper mapper)
        {
            this.employeeReposatory = employeeReposatory;
            this.mapper = mapper;
        }

        public IEnumerable<EmployeeDto> GetAllEmployees()
        {
            // Query لم يتم تنفيذه بعد
            var query = employeeReposatory.GetAll()
                .OrderBy(e => e.Name);

            // تنفيذ فعلي وتحويل داخل SQL (أفضل أداء)
            return query.ProjectTo<EmployeeDto>(mapper.ConfigurationProvider).ToList();
        }

        public EmployeeDetailsDto GetEmployeeById(int id)
        {
            var employee = employeeReposatory.GetAll()
                .FirstOrDefault(e => e.Id == id);

            return mapper.Map<EmployeeDetailsDto>(employee);
        }

        public int AddEmployee(CreatedEmployeeDto dto)
        {
            var Emp = mapper.Map<Employee>(dto);

            Emp.CreatedBy = 1;
            Emp.CreatedOn = DateTime.Now;
            Emp.LastModifiedBy = 1;
            Emp.LastModifiedOn = DateTime.Now;

            return employeeReposatory.Add(Emp);
        }

        public int UpdateEmployee(UpdateEmployeeDto dto)
        {
            var Emp = mapper.Map<Employee>(dto);

            Emp.LastModifiedBy = 1;
            Emp.LastModifiedOn = DateTime.Now;

            return employeeReposatory.Update(Emp);
        }

        public Employee DeleteEmployee(int? id)
        {
            if (id is not null)
                return employeeReposatory.Delete(id.Value);
            else
                return null;
        }
    }

}
