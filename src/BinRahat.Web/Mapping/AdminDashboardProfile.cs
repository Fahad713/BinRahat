using System.Globalization;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Dashboard;
using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Models.ViewModels.Admin;
using BinRahat.Web.Services.Common;

namespace BinRahat.Web.Mapping;

/// <summary>Admin dashboard: numbers as text, the sales chart as bar heights.</summary>
public class AdminDashboardProfile : Profile
{
    public AdminDashboardProfile()
    {
        CreateMap<ProductVariant, LowStockDto>()
            .ForCtorParam(nameof(LowStockDto.ProductName), o => o.MapFrom(s => s.Product.Name))
            .ForCtorParam(nameof(LowStockDto.VariantTitle), o => o.MapFrom(s => s.Title));

        CreateMap<LowStockDto, DashboardLowStockViewModel>()
            .ForMember(d => d.Name, o => o.MapFrom(s => s.VariantTitle == "Default" ? s.ProductName : $"{s.ProductName} ({s.VariantTitle})"));
        CreateMap<TopProductDto, DashboardTopProductViewModel>()
            .ForMember(d => d.RevenueText, o => o.MapFrom(s => MoneyFormatter.Format(s.Revenue)));

        CreateMap<DashboardDto, AdminDashboardViewModel>()
            .ForMember(d => d.AdminName, o => o.Ignore())
            .ForMember(d => d.CanEditCatalog, o => o.Ignore())
            .ForMember(d => d.TodayText, o => o.Ignore())
            .ForMember(d => d.RevenueTodayText, o => o.MapFrom(s => MoneyFormatter.Format(s.RevenueToday)))
            .ForMember(d => d.Revenue7DaysText, o => o.MapFrom(s => MoneyFormatter.Format(s.Revenue7Days)))
            .ForMember(d => d.Revenue30DaysText, o => o.MapFrom(s => MoneyFormatter.Format(s.Revenue30Days)))
            .ForMember(d => d.Chart, o => o.MapFrom(s => Chart(s.Last14Days)));
    }

    private static List<DashboardBarViewModel> Chart(List<DailySalesDto> days)
    {
        var max = days.Count == 0 ? 0 : days.Max(d => d.Revenue);
        return days.Select(d => new DashboardBarViewModel
        {
            Label = d.Day.ToString("d MMM", CultureInfo.InvariantCulture),
            Tooltip = $"{d.Day.ToString("ddd d MMM", CultureInfo.InvariantCulture)}: {MoneyFormatter.Format(d.Revenue)} from {d.Orders} order{(d.Orders == 1 ? "" : "s")}",
            HeightPercent = max <= 0 ? 0 : (int)Math.Round(d.Revenue / max * 100)
        }).ToList();
    }
}
