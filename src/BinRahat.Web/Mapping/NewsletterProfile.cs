using AutoMapper;
using BinRahat.Web.Models.DTOs.NewsletterSubscriber;
using BinRahat.Web.Models.Entities.Customers;
using BinRahat.Web.Models.ViewModels.Newsletter;

namespace BinRahat.Web.Mapping;

public class NewsletterProfile : Profile
{
    public NewsletterProfile()
    {
        CreateMap<NewsletterSignupViewModel, SubscribeNewsletterDto>();

        CreateMap<SubscribeNewsletterDto, NewsletterSubscriber>()
            .IgnoreBaseEntityMembers()
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Trim().ToLowerInvariant()))
            .ForMember(d => d.UnsubscribedAt, o => o.Ignore());
    }
}
