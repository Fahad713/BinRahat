using System.Globalization;
using AutoMapper;
using BinRahat.Web.Models.DTOs.Settings;
using BinRahat.Web.Models.DTOs.StoreSetting;
using BinRahat.Web.Models.Entities.Settings;
using BinRahat.Web.Models.ViewModels.Admin.Settings;

namespace BinRahat.Web.Mapping;

/// <summary>Admin settings: store details ↔ key/value rows, and the payment / email / SMS pages.</summary>
public class AdminSettingsProfile : Profile
{
    public AdminSettingsProfile()
    {
        CreateMap<StoreInfoDto, StoreSettingsFormViewModel>();
        CreateMap<StoreSettingsFormViewModel, StoreSettingsEditDto>();

        // Typed store settings → the key/value rows they are stored in.
        CreateMap<StoreSettingsEditDto, Dictionary<string, string?>>().ConvertUsing((s, _) => new Dictionary<string, string?>
        {
            [StoreSettingKeys.StoreName] = s.StoreName.Trim(),
            [StoreSettingKeys.FooterTagline] = Clean(s.FooterTagline),
            [StoreSettingKeys.ContactPhone] = Clean(s.ContactPhone),
            [StoreSettingKeys.ContactEmail] = Clean(s.ContactEmail),
            [StoreSettingKeys.ContactWhatsApp] = Clean(s.ContactWhatsApp),
            [StoreSettingKeys.ContactCity] = Clean(s.ContactCity),
            [StoreSettingKeys.SocialInstagram] = Clean(s.InstagramUrl),
            [StoreSettingKeys.SocialFacebook] = Clean(s.FacebookUrl),
            [StoreSettingKeys.SocialTikTok] = Clean(s.TikTokUrl),
            [StoreSettingKeys.ShippingFlatFee] = s.ShippingFlatFee.ToString("0.##", CultureInfo.InvariantCulture),
            [StoreSettingKeys.ShippingFreeAbove] = s.ShippingFreeAbove?.ToString("0.##", CultureInfo.InvariantCulture)
        });

        CreateMap<IntegrationFieldDto, IntegrationFieldViewModel>()
            .ForMember(d => d.Index, o => o.Ignore());
        CreateMap<IntegrationSettingsDto, IntegrationSettingsViewModel>()
            .ForMember(d => d.Title, o => o.Ignore())
            .ForMember(d => d.Intro, o => o.Ignore())
            .ForMember(d => d.Groups, o => o.Ignore())
            .AfterMap((s, d, ctx) =>
            {
                var fields = ctx.Mapper.Map<List<IntegrationFieldViewModel>>(s.Fields);
                for (var i = 0; i < fields.Count; i++) fields[i].Index = i;
                d.Groups = fields.GroupBy(f => s.Fields[f.Index].Group)
                    .Select(g => new IntegrationGroupViewModel { Name = g.Key, Fields = g.ToList() })
                    .ToList();
            });
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
