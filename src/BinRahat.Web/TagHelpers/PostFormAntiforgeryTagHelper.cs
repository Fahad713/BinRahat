using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace BinRahat.Web.TagHelpers;

/// <summary>
/// Adds the anti-forgery token to every POST form, including forms with a plain <c>action="/..."</c>
/// (the built-in form tag helper only adds it for asp-action forms). Skips forms that already have one.
/// </summary>
[HtmlTargetElement("form", Attributes = "method")]
public class PostFormAntiforgeryTagHelper(IAntiforgery antiforgery) : TagHelper
{
    // Run after the built-in FormTagHelper so its token (if any) is already there.
    public override int Order => int.MaxValue;

    [ViewContext]
    [HtmlAttributeNotBound]
    public ViewContext ViewContext { get; set; } = default!;

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        var method = output.Attributes["method"]?.Value?.ToString();
        if (!string.Equals(method, "post", StringComparison.OrdinalIgnoreCase)) return;

        var content = (await output.GetChildContentAsync()).GetContent();
        if (content.Contains("__RequestVerificationToken") || output.PostContent.GetContent().Contains("__RequestVerificationToken")) return;

        var tokens = antiforgery.GetAndStoreTokens(ViewContext.HttpContext);
        output.PostContent.AppendHtml($"<input name=\"{tokens.FormFieldName}\" type=\"hidden\" value=\"{tokens.RequestToken}\" />");
    }
}
