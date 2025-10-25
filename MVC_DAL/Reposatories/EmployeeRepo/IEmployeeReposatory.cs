using MVC_DAL.Models.Employees;
using MVC_DAL.Reposatories.GenericRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_DAL.Reposatories.EmployeeRepo
{
    public interface IEmployeeReposatory:IGenericReposatory<Employee>
    {
        
    }
}
