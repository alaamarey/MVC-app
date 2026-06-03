using AutoMapper;
using DAL.Models;
using ITIMVCPL.ViewModels;

namespace ITIMVCPL.Profiles
{
    public class ApplicationUserProfile : Profile
    {
        public ApplicationUserProfile()
        {
            CreateMap<RegisterViewModel, ApplicationUser>()
                .ForMember(d => d.PasswordHash, o => o.MapFrom(s => s.Password))
                .ReverseMap();


            CreateMap<ApplicationUser, UserViewModel>()
                .ForMember(d => d.Password, o => o.MapFrom(s => s.PasswordHash))
                .ReverseMap();

        }

        
    }
}
