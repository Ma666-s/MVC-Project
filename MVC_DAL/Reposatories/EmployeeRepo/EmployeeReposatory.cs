using MVC_DAL.Contexts;
using MVC_DAL.Models.Department;
using MVC_DAL.Models.Employees;
using MVC_DAL.Reposatories.GenericRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_DAL.Reposatories.EmployeeRepo
{
    public class EmployeeReposatory :GenericReposatory<Employee>, IEmployeeReposatory
    {
        public readonly ApplicationDbContext _context;

        public EmployeeReposatory(ApplicationDbContext context):base(context)
        {
            _context = context;
        }
     
    }
}
