using AutoMapper;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.ViewModels.Admin.Common;

namespace BinRahat.Web.Mapping;

/// <summary>Maps shared by every admin list.</summary>
public class AdminCommonProfile : Profile
{
    public AdminCommonProfile()
    {
        CreateMap<ListQueryViewModel, ListQueryDto>()
            .ForMember(d => d.Search, o => o.MapFrom(s => s.Q))
            .ForMember(d => d.PageSize, o => o.Ignore());

        // Any page of DTOs → the admin list of row view models (the row map comes from each table's profile).
        CreateMap(typeof(PagedResultDto<>), typeof(AdminListViewModel<>))
            .ForMember(nameof(AdminListViewModel<object>.Chrome), o => o.Ignore());
    }
}
