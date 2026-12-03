using AutoMapper;
using BinRahat.Web.Models.DTOs.Account;
using BinRahat.Web.Models.DTOs.Address;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.DTOs.Customer;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.DTOs.Staff;
using BinRahat.Web.Models.Entities.Customers;
using BinRahat.Web.Models.Entities.Identity;
using BinRahat.Web.Models.ViewModels.Account;
using BinRahat.Web.Models.ViewModels.Admin.People;
using BinRahat.Web.Services.Common;

namespace BinRahat.Web.Mapping;

/// <summary>Accounts, addresses, customers and staff: entities ↔ DTOs ↔ view models.</summary>
public class PeopleProfile : Profile
{
    public PeopleProfile()
    {
        // ---------- Own account ----------
        CreateMap<ApplicationUser, ProfileDto>()
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email ?? string.Empty));
        CreateMap<UpdateProfileDto, ApplicationUser>(MemberList.Source);
        CreateMap<ProfileDto, ProfileFormViewModel>()
            .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.PhoneNumber == null ? null : PhoneNumberHelper.ToLocalDisplay(s.PhoneNumber)));
        CreateMap<ProfileFormViewModel, UpdateProfileDto>();
        CreateMap<ChangePasswordViewModel, ChangePasswordDto>();
        CreateMap<ResetPasswordViewModel, ResetPasswordDto>();

        // ---------- Addresses ----------
        CreateMap<Address, AddressDto>();
        CreateMap<AddressEditDto, Address>()
            .IgnoreBaseEntityMembers()
            .ForMember(d => d.UserId, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore());
        CreateMap<AddressDto, AddressCardViewModel>()
            .ForMember(d => d.PhoneText, o => o.MapFrom(s => PhoneNumberHelper.ToLocalDisplay(s.Phone)))
            .ForMember(d => d.Lines, o => o.MapFrom(s => AddressLines(s)));
        CreateMap<AddressDto, AddressFormViewModel>()
            .ForMember(d => d.Phone, o => o.MapFrom(s => PhoneNumberHelper.ToLocalDisplay(s.Phone)));
        CreateMap<AddressFormViewModel, AddressEditDto>();

        // ---------- Customer's orders ----------
        CreateMap<OrderSummaryDto, AccountOrderRowViewModel>()
            .ForMember(d => d.PlacedAtText, o => o.MapFrom(s => DateDisplay.Date(s.PlacedAt)))
            .ForMember(d => d.StatusText, o => o.MapFrom(s => OrderDisplay.Status(s.Status)))
            .ForMember(d => d.StatusTone, o => o.MapFrom(s => OrderDisplay.StatusTone(s.Status)))
            .ForMember(d => d.GrandTotalText, o => o.MapFrom(s => MoneyFormatter.Format(s.GrandTotal)))
            .ForMember(d => d.Url, o => o.MapFrom(s => "/account/orders/" + s.OrderNumber));
        CreateMap<PagedResultDto<OrderSummaryDto>, AccountOrdersViewModel>()
            .ForMember(d => d.Orders, o => o.MapFrom(s => s.Items))
            .ForMember(d => d.Pager, o => o.Ignore());

        // ---------- Admin: customers ----------
        CreateMap<ApplicationUser, CustomerSummaryDto>()
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email ?? string.Empty))
            .ForMember(d => d.OrderCount, o => o.Ignore())
            .ForMember(d => d.TotalSpent, o => o.Ignore());
        CreateMap<ApplicationUser, CustomerDetailDto>()
            .IncludeBase<ApplicationUser, CustomerSummaryDto>()
            .ForMember(d => d.Addresses, o => o.Ignore())
            .ForMember(d => d.RecentOrders, o => o.Ignore())
            .ForMember(d => d.WishlistCount, o => o.Ignore());
        CreateMap<CustomerOrderStats, CustomerSummaryDto>(MemberList.Source);
        CreateMap<CustomerOrderStats, CustomerDetailDto>(MemberList.Source);

        CreateMap<CustomerSummaryDto, CustomerRowViewModel>()
            .ForMember(d => d.PhoneText, o => o.MapFrom(s => s.PhoneNumber == null ? null : PhoneNumberHelper.ToLocalDisplay(s.PhoneNumber)))
            .ForMember(d => d.JoinedText, o => o.MapFrom(s => DateDisplay.Date(s.CreatedAt)))
            .ForMember(d => d.LastLoginText, o => o.MapFrom(s => s.LastLoginAt.HasValue ? DateDisplay.Date(s.LastLoginAt.Value) : "Never"))
            .ForMember(d => d.SpentText, o => o.MapFrom(s => MoneyFormatter.Format(s.TotalSpent)));
        CreateMap<CustomerDetailDto, CustomerDetailViewModel>()
            .IncludeBase<CustomerSummaryDto, CustomerRowViewModel>()
            .ForMember(d => d.PhoneHref, o => o.MapFrom(s => s.PhoneNumber == null ? null : "tel:+" + s.PhoneNumber.TrimStart('+')))
            .ForMember(d => d.Orders, o => o.MapFrom(s => s.RecentOrders));

        // ---------- Admin: staff ----------
        CreateMap<ApplicationUser, StaffMemberDto>()
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email ?? string.Empty))
            .ForMember(d => d.Role, o => o.Ignore())
            .ForMember(d => d.IsYou, o => o.Ignore());
        CreateMap<StaffMemberDto, StaffRowViewModel>()
            .ForMember(d => d.RoleDescription, o => o.MapFrom(s => AppRoles.Describe(s.Role)))
            .ForMember(d => d.JoinedText, o => o.MapFrom(s => DateDisplay.Date(s.CreatedAt)))
            .ForMember(d => d.LastLoginText, o => o.MapFrom(s => s.LastLoginAt.HasValue ? DateDisplay.DateTimeText(s.LastLoginAt.Value) : "Never"));
        CreateMap<StaffCreateViewModel, CreateStaffDto>();
        CreateMap<CreateStaffDto, ApplicationUser>(MemberList.None)
            .ForMember(d => d.UserName, o => o.MapFrom(s => s.Email.Trim()))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Trim()))
            .ForMember(d => d.FullName, o => o.MapFrom(s => s.FullName.Trim()));
    }

    private static List<string> AddressLines(AddressDto a)
    {
        var lines = new List<string> { a.AddressLine1 };
        if (!string.IsNullOrWhiteSpace(a.AddressLine2)) lines.Add(a.AddressLine2);
        lines.Add(string.Join(", ", new[] { a.City, a.Province, a.PostalCode }.Where(x => !string.IsNullOrWhiteSpace(x))));
        return lines;
    }
}
