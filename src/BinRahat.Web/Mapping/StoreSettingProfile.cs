using System.Globalization;
using AutoMapper;
using BinRahat.Web.Models.DTOs.StoreSetting;
using BinRahat.Web.Models.Entities.Settings;
using BinRahat.Web.Models.ViewModels.Shared;

namespace BinRahat.Web.Mapping;

public class StoreSettingProfile : Profile
{
    public StoreSettingProfile()
    {
        // Key/value settings rows → typed store info
        CreateMap<IReadOnlyDictionary<string, string?>, StoreInfoDto>().ConvertUsing<StoreInfoConverter>();

        // Store info → header and footer view models
        CreateMap<StoreInfoDto, SiteHeaderViewModel>()
            .ForMember(d => d.WhatsAppNumber, o => o.MapFrom(s => s.ContactWhatsApp))
            .ForMember(d => d.ShopMenu, o => o.Ignore())
            .ForMember(d => d.CartCount, o => o.Ignore())
            .ForMember(d => d.IsSignedIn, o => o.Ignore())
            .ForMember(d => d.IsAdmin, o => o.Ignore())
            .ForMember(d => d.UserFirstName, o => o.Ignore());

        CreateMap<StoreInfoDto, SiteFooterViewModel>()
            .ForMember(d => d.Tagline, o => o.MapFrom(s => s.FooterTagline))
            .ForMember(d => d.Phone, o => o.MapFrom(s => s.ContactPhone))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.ContactEmail))
            .ForMember(d => d.City, o => o.MapFrom(s => s.ContactCity))
            .ForMember(d => d.WhatsAppUrl, o => o.MapFrom(s => ToWhatsAppUrl(s.ContactWhatsApp)))
            .ForMember(d => d.ShopLinks, o => o.Ignore())
            .ForMember(d => d.PaymentMethods, o => o.Ignore())
            .ForMember(d => d.Year, o => o.Ignore());
    }

    private static string? ToWhatsAppUrl(string? number)
    {
        if (string.IsNullOrWhiteSpace(number)) return null;
        var digits = new string(number.Where(char.IsDigit).ToArray());
        if (digits.StartsWith('0')) digits = "92" + digits[1..];
        return $"https://wa.me/{digits}";
    }

    private sealed class StoreInfoConverter : ITypeConverter<IReadOnlyDictionary<string, string?>, StoreInfoDto>
    {
        public StoreInfoDto Convert(IReadOnlyDictionary<string, string?> source, StoreInfoDto? destination, ResolutionContext context)
        {
            string? Get(string key) => source.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value) ? value : null;
            decimal? GetDecimal(string key) =>
                decimal.TryParse(Get(key), NumberStyles.Number, CultureInfo.InvariantCulture, out var d) ? d : null;

            return new StoreInfoDto
            {
                StoreName = Get(StoreSettingKeys.StoreName) ?? "Bin Rahat",
                AnnouncementText = Get(StoreSettingKeys.AnnouncementText),
                FooterTagline = Get(StoreSettingKeys.FooterTagline),
                ContactPhone = Get(StoreSettingKeys.ContactPhone),
                ContactEmail = Get(StoreSettingKeys.ContactEmail),
                ContactWhatsApp = Get(StoreSettingKeys.ContactWhatsApp),
                ContactCity = Get(StoreSettingKeys.ContactCity),
                InstagramUrl = Get(StoreSettingKeys.SocialInstagram),
                FacebookUrl = Get(StoreSettingKeys.SocialFacebook),
                TikTokUrl = Get(StoreSettingKeys.SocialTikTok),
                ShippingFlatFee = GetDecimal(StoreSettingKeys.ShippingFlatFee) ?? 0m,
                ShippingFreeAbove = GetDecimal(StoreSettingKeys.ShippingFreeAbove)
            };
        }
    }
}
