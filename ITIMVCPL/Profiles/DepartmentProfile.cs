using AutoMapper;
using DAL.Models;
using ITIMVCPL.ViewModels;

namespace ITIMVCPL.Profiles
{
    public class DepartmentProfile : Profile
    {
        public DepartmentProfile()
        {
            CreateMap<Department, DepartmentViewModel>()
                .ForMember(d => d.EmployeesName,
                  (o => o.MapFrom(s => s.Employees.Select(e => e.Name))))
                .ReverseMap();
        }

    }
}
