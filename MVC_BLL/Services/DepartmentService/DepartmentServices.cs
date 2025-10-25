using AutoMapper;
using MVC_BLL.Dtos.DepartmentDtos;
using MVC_DAL.Models.Department;
using MVC_DAL.Reposatories.DepartmentRepo;

namespace MVC_BLL.Services.DepartmentService
{
    public class DepartmentServices : IDepartmentService
    {
        private readonly IDepartmentReposatory _reposatory;
        private readonly IMapper _mapper;

        public DepartmentServices(IDepartmentReposatory reposatory, IMapper mapper)
        {
            _reposatory = reposatory;
            _mapper = mapper;
        }

        public IEnumerable<DepartmentDto> GetAllDepartments()
        {
            var departments = _reposatory.GetAll();
            return _mapper.Map<IEnumerable<DepartmentDto>>(departments);
        }

        public DepartmentDetailsDto GetDepartmentById(int id)
        {
            var department = _reposatory.GetById(id);
            return department is null ? null : _mapper.Map<DepartmentDetailsDto>(department);
        }

        public int AddDepartment(DepartmentCreatedDto dto)
        {
            var department = _mapper.Map<Department>(dto);
            department.CreatedBy = 1;
            department.LastModifiedBy = 1;
            department.CreatedOn = DateTime.Now;
            department.LastModifiedOn = DateTime.Now;
            department.IsDeleted = false;

            return _reposatory.Add(department);
        }

        public int UpdateDepartment(UpdateDepartmentDto dto)
        {
            var department = _mapper.Map<Department>(dto);
            department.LastModifiedBy = 1;
            department.LastModifiedOn = DateTime.Now;
            department.IsDeleted = false;

            return _reposatory.Update(department);
        }

        public Department DeleteDepartment(int id)
        {
            return _reposatory.Delete(id);
        }
    }
}
