using AutoMapper;
using BinRahat.Web.Models.DTOs.Common;
using BinRahat.Web.Models.ViewModels.Admin.Common;
using BinRahat.Web.Models.ViewModels.Admin.Content;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Areas.Admin.Controllers;

/// <summary>Messages sent from the contact page. Opening one marks it read; archiving hides it (nothing is deleted).</summary>
[Route("admin/messages")]
public class MessagesController(IContactService contact, IMapper mapper) : AdminControllerBase
{
    private const string BaseUrl = "/admin/messages";

    [HttpGet("")]
    public async Task<IActionResult> Index([FromQuery] ListQueryViewModel query, CancellationToken ct)
    {
        var page = await contact.GetPageAsync(mapper.Map<ListQueryDto>(query), ct);
        var model = mapper.Map<AdminListViewModel<MessageRowViewModel>>(page);
        model.Chrome = AdminListChromeBuilder.Build(BaseUrl, "Messages", "Message", query, page.TotalPages,
            "Name, email or words", "Messages from the contact page. Reply by email; archive a message once it's handled.", canCreate: false);
        model.Chrome.Filters[0].Label = "Inbox";
        model.Chrome.Filters[1].Label = "Archived";
        return View(model);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var message = await contact.OpenAsync(id, ct);
        return message is null ? NotFound() : View(mapper.Map<MessageRowViewModel>(message));
    }

    [HttpPost("{id:int}/archive")]
    public async Task<IActionResult> Archive(int id, CancellationToken ct)
    {
        var result = await contact.SetActiveAsync(id, false, ct);
        Toast(result.Succeeded ? "Message archived." : string.Join(" ", result.Errors));
        return Redirect(BaseUrl);
    }

    [HttpPost("{id:int}/restore")]
    public async Task<IActionResult> Restore(int id, CancellationToken ct)
    {
        var result = await contact.SetActiveAsync(id, true, ct);
        Toast(result.Succeeded ? "Message moved back to the inbox." : string.Join(" ", result.Errors));
        return Redirect($"{BaseUrl}/{id}");
    }
}
