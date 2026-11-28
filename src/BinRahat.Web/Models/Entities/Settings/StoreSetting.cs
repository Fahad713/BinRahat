using BinRahat.Web.Models.Entities.Common;

namespace BinRahat.Web.Models.Entities.Settings;

/// <summary>
/// Key/value store settings editable from the admin (announcement text, shipping fee,
/// free-shipping threshold, contact details, social links...). See <see cref="StoreSettingKeys"/>.
/// </summary>
public class StoreSetting : BaseEntity
{
    public string Key { get; set; } = string.Empty;
    public string? Value { get; set; }
    public string Group { get; set; } = "General";
    public string? Description { get; set; }
}
