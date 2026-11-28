using AutoMapper;
using BinRahat.Web.Models.DTOs.Account;
using BinRahat.Web.Models.Entities.Identity;
using BinRahat.Web.Models.ViewModels.Account;

namespace BinRahat.Web.Mapping;

public class AccountProfile : Profile
{
    public AccountProfile()
    {
        CreateMap<LoginViewModel, LoginDto>();
        CreateMap<RegisterViewModel, RegisterDto>();

        // Only the profile fields; Identity sets the password hash, security stamp, etc.
        CreateMap<RegisterDto, ApplicationUser>(MemberList.None)
            .ForMember(d => d.UserName, o => o.MapFrom(s => s.Email.Trim()))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Trim()))
            .ForMember(d => d.FullName, o => o.MapFrom(s => s.FullName.Trim()))
            .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.PhoneNumber));
    }
}
