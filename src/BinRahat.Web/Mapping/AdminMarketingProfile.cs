using AutoMapper;
using BinRahat.Web.Models.DTOs.NewsletterSubscriber;
using BinRahat.Web.Models.DTOs.Review;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Models.Entities.Customers;
using BinRahat.Web.Models.ViewModels.Admin.Marketing;
using BinRahat.Web.Services.Common;

namespace BinRahat.Web.Mapping;

/// <summary>Admin marketing maps: review moderation and newsletter subscribers.</summary>
public class AdminMarketingProfile : Profile
{
    public AdminMarketingProfile()
    {
        CreateMap<Review, ReviewAdminDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.Name))
            .ForMember(d => d.ProductSlug, o => o.MapFrom(s => s.Product.Slug));
        CreateMap<ReviewListQueryViewModel, ReviewAdminQueryDto>()
            .ForMember(d => d.Search, o => o.MapFrom(s => s.Q))
            .ForMember(d => d.PageSize, o => o.Ignore());
        CreateMap<ReviewAdminDto, ReviewRowViewModel>()
            .ForMember(d => d.ProductUrl, o => o.MapFrom(s => "/products/" + s.ProductSlug))
            .ForMember(d => d.Stars, o => o.MapFrom(s => new string('★', Math.Clamp(s.Rating, 0, 5)) + new string('☆', 5 - Math.Clamp(s.Rating, 0, 5))))
            .ForMember(d => d.DateText, o => o.MapFrom(s => DateDisplay.Date(s.CreatedAt)));

        CreateMap<NewsletterSubscriber, SubscriberDto>();
        CreateMap<SubscriberDto, SubscriberRowViewModel>()
            .ForMember(d => d.JoinedText, o => o.MapFrom(s => DateDisplay.Date(s.CreatedAt)))
            .ForMember(d => d.UnsubscribedText, o => o.MapFrom(s => DateDisplay.Date(s.UnsubscribedAt)));
    }
}
