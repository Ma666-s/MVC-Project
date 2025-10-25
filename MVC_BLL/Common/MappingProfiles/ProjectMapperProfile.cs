using AutoMapper;
using MVC_BLL.Dtos.DepartmentDtos;
using MVC_BLL.Dtos.EmployeeDtos;
using MVC_DAL.Models.Department;
using MVC_DAL.Models.Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_BLL.Common.MappingProfiles
{
    public class ProjectMapperProfile:Profile
    {
        public ProjectMapperProfile()
        {
            // ✅ Employee mappings
            CreateMap<Employee, EmployeeDto>().ReverseMap();
            CreateMap<Employee, EmployeeDetailsDto>().ReverseMap();
            CreateMap<CreatedEmployeeDto, Employee>().ReverseMap();
            CreateMap<UpdateEmployeeDto, Employee>().ReverseMap(); // ← الحلّ هنا
            CreateMap<EmployeeDetailsDto, UpdateEmployeeDto>().ReverseMap();
            // ✅ Department mappings
            CreateMap<Department, DepartmentDto>().ReverseMap();
            CreateMap<Department, DepartmentCreatedDto>().ReverseMap();
            CreateMap<Department, UpdateDepartmentDto>().ReverseMap();

            CreateMap<Department, DepartmentDetailsDto>()
                .ForMember(dest => dest.CreatedOn,
                           opt => opt.MapFrom(src => DateOnly.FromDateTime(src.CreatedOn)))
                .ForMember(dest => dest.LastModifiedOn,
                           opt => opt.MapFrom(src => DateOnly.FromDateTime(src.LastModifiedOn)))
                .ReverseMap()
                .ForMember(dest => dest.CreatedOn,
                           opt => opt.MapFrom(src => src.CreatedOn.ToDateTime(TimeOnly.MinValue)))
                .ForMember(dest => dest.LastModifiedOn,
                           opt => opt.MapFrom(src => src.LastModifiedOn.ToDateTime(TimeOnly.MinValue)));
        }
    }
}
