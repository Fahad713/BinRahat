using AutoMapper;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.ViewModels.Search;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Controllers;

/// <summary>The search results page and the live search drop-down in the header.</summary>
public class SearchController(IProductService productService, IMapper mapper) : Controller
{
    [HttpGet("search")]
    public async Task<IActionResult> Index([FromQuery] SearchQueryModel query, CancellationToken ct)
    {
        var model = new SearchPageViewModel();
        if (!string.IsNullOrWhiteSpace(query.Q))
        {
            var cards = await productService.GetCardsAsync(mapper.Map<ProductFilterDto>(query), ct);
            mapper.Map(cards, model);
            var suggestions = await productService.GetSuggestionsAsync(query.Q, 1, ct);
            model.Categories = mapper.Map<List<CategoryLinkViewModel>>(suggestions.Categories);
        }
        mapper.Map(query, model);
        return View(model);
    }

    /// <summary>JSON for the header search: a few products, matching categories and the total.</summary>
    [HttpGet("search/suggest")]
    [ResponseCache(Duration = 60, Location = ResponseCacheLocation.Client)]
    public async Task<IActionResult> Suggest(string? q, CancellationToken ct)
    {
        var suggestions = await productService.GetSuggestionsAsync(q ?? string.Empty, 6, ct);
        return Json(mapper.Map<SearchSuggestionsViewModel>(suggestions));
    }
}
