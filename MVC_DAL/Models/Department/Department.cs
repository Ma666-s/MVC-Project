using MVC_DAL.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_DAL.Models.Department
{
    public class Department:Base_Entity
    {
        public string name { get; set; }
        public string code { get; set; }
        public string? description { get; set; }

    }
}
