using MVC_DAL.Contexts;
using MVC_DAL.Models.Employees;
using MVC_DAL.Reposatories.GenericRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_DAL.Reposatories.DepartmentRepo
{
    public class DepartmentReposatory : GenericReposatory<Department>, IDepartmentReposatory
    {
        private readonly ApplicationDbContext _context;

        public DepartmentReposatory(ApplicationDbContext context):base(context)
        {
            _context = context;
        }
    }

}
