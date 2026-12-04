using AutoMapper;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.DTOs.StoreSetting;
using BinRahat.Web.Models.ViewModels.Admin.Orders;
using BinRahat.Web.Services.Common;

namespace BinRahat.Web.Mapping;

/// <summary>Admin orders: list filters (Pakistan dates → UTC bounds) and the printable invoice.</summary>
public class AdminOrdersProfile : Profile
{
    public AdminOrdersProfile()
    {
        CreateMap<AdminOrderQueryModel, OrderAdminQueryDto>()
            .ForMember(d => d.Search, o => o.MapFrom(s => s.Q))
            .ForMember(d => d.FromUtc, o => o.MapFrom(s => s.From.HasValue ? DateDisplay.FromPakistan(s.From.Value.ToDateTime(TimeOnly.MinValue)) : (DateTime?)null))
            .ForMember(d => d.ToUtc, o => o.MapFrom(s => s.To.HasValue ? DateDisplay.FromPakistan(s.To.Value.AddDays(1).ToDateTime(TimeOnly.MinValue)) : (DateTime?)null));

        CreateMap<StoreInfoDto, InvoiceStoreViewModel>()
            .ForMember(d => d.ContactLines, o => o.MapFrom(s => new[] { s.ContactCity, s.ContactPhone, s.ContactEmail }
                .Where(x => !string.IsNullOrWhiteSpace(x)).ToList()));
    }
}
