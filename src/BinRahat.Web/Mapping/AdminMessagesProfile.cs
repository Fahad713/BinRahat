using AutoMapper;
using BinRahat.Web.Models.DTOs.Content;
using BinRahat.Web.Models.ViewModels.Admin.Content;
using BinRahat.Web.Services.Common;

namespace BinRahat.Web.Mapping;

/// <summary>Admin inbox of contact form messages.</summary>
public class AdminMessagesProfile : Profile
{
    public AdminMessagesProfile()
    {
        CreateMap<ContactMessageAdminDto, MessageRowViewModel>()
            .ForMember(d => d.DateText, o => o.MapFrom(s => DateDisplay.DateTimeText(s.CreatedAt)))
            .ForMember(d => d.ReplyHref, o => o.MapFrom(s => "mailto:" + s.Email + "?subject=" + Uri.EscapeDataString("Re: " + (s.Subject ?? "your message to Bin Rahat"))));
    }
}
