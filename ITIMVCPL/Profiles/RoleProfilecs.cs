using AutoMapper;
using ITIMVCPL.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace ITIMVCPL.Profiles
{
    public class RoleProfilecs : Profile
    {

        public RoleProfilecs()
        {

            CreateMap<IdentityRole, RoleViewModel>().ReverseMap();
        }

    }
}
