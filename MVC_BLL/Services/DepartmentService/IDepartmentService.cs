using MVC_BLL.Dtos.DepartmentDtos;
using MVC_DAL.Models.Department;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_BLL.Services.DepartmentService
{
    public interface IDepartmentService
    {
        public IEnumerable<DepartmentDto> GetAllDepartments();
        public DepartmentDetailsDto GetDepartmentById(int id);
        public int AddDepartment(DepartmentCreatedDto dto);
        public int UpdateDepartment(UpdateDepartmentDto dto);
        public Department DeleteDepartment(int id);
    }
}
