using AutoMapper;
using BinRahat.Web.Models.DTOs.Account;
using BinRahat.Web.Models.DTOs.Address;
using BinRahat.Web.Models.DTOs.Product;
using BinRahat.Web.Models.ViewModels.Account;
using BinRahat.Web.Models.ViewModels.Catalog;
using BinRahat.Web.Models.ViewModels.Orders;
using BinRahat.Web.Models.ViewModels.Shop;
using BinRahat.Web.Services.Common;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BinRahat.Web.Controllers;

/// <summary>The signed-in customer's account: overview, orders, addresses, wishlist and profile.</summary>
[Authorize]
[Route("account")]
public class MyAccountController(
    IAccountService account,
    IOrderService orders,
    IAddressService addresses,
    IWishlistService wishlist,
    IProductService products,
    IMapper mapper) : Controller
{
    public static readonly string[] Provinces = ["Punjab", "Sindh", "Khyber Pakhtunkhwa", "Balochistan", "Islamabad Capital Territory", "Gilgit-Baltistan", "Azad Kashmir"];

    // ---------- Overview ----------
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var profile = await account.GetProfileAsync(ct);
        if (profile is null) return RedirectToAction("Login", "Account");

        var recent = await orders.GetMyOrdersAsync(1, 3, ct);
        var defaultAddress = await addresses.GetDefaultAsync(ct);
        Section(AccountSection.Overview);
        return View(new AccountDashboardViewModel
        {
            FirstName = profile.FullName.Split(' ', 2)[0],
            Email = profile.Email,
            OrderCount = recent.TotalCount,
            WishlistCount = (await wishlist.GetProductIdsAsync(ct)).Count,
            RecentOrders = mapper.Map<List<AccountOrderRowViewModel>>(recent.Items),
            DefaultAddress = defaultAddress is null ? null : mapper.Map<AddressCardViewModel>(defaultAddress)
        });
    }

    // ---------- Orders ----------
    [HttpGet("orders")]
    public async Task<IActionResult> Orders(int page = 1, CancellationToken ct = default)
    {
        var result = await orders.GetMyOrdersAsync(page, 10, ct);
        var model = mapper.Map<AccountOrdersViewModel>(result);
        model.Pager = PagerViewModel.Create(result.Page, result.TotalPages, p => p == 1 ? "/account/orders" : $"/account/orders?page={p}");
        Section(AccountSection.Orders);
        return View(model);
    }

    [HttpGet("orders/{orderNumber}")]
    public async Task<IActionResult> Order(string orderNumber, CancellationToken ct)
    {
        var order = await orders.GetForCustomerAsync(orderNumber, ct);
        if (order is null) return NotFound();
        Section(AccountSection.Orders);
        return View(mapper.Map<OrderConfirmationViewModel>(order));
    }

    // ---------- Addresses ----------
    [HttpGet("addresses")]
    public async Task<IActionResult> Addresses(CancellationToken ct)
    {
        var list = await addresses.GetMineAsync(ct);
        Section(AccountSection.Addresses);
        return View(new AccountAddressesViewModel
        {
            Addresses = mapper.Map<List<AddressCardViewModel>>(list),
            CanAddMore = list.Count < Services.Customers.AddressService.MaxAddresses
        });
    }

    [HttpGet("addresses/new")]
    public IActionResult NewAddress() => AddressPage(null, new AddressFormViewModel());

    [HttpPost("addresses/new")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NewAddress([Bind(Prefix = "Form")] AddressFormViewModel form, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var result = await addresses.CreateAsync(mapper.Map<AddressEditDto>(form), ct);
            if (result.Succeeded)
            {
                TempData["Toast"] = "Address saved.";
                return Redirect("/account/addresses");
            }
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error);
        }
        return AddressPage(null, form);
    }

    [HttpGet("addresses/{id:int}")]
    public async Task<IActionResult> EditAddress(int id, CancellationToken ct)
    {
        var address = await addresses.GetMineAsync(id, ct);
        return address is null ? NotFound() : AddressPage(id, mapper.Map<AddressFormViewModel>(address));
    }

    [HttpPost("addresses/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditAddress(int id, [Bind(Prefix = "Form")] AddressFormViewModel form, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var result = await addresses.UpdateAsync(id, mapper.Map<AddressEditDto>(form), ct);
            if (result.Succeeded)
            {
                TempData["Toast"] = "Address saved.";
                return Redirect("/account/addresses");
            }
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error);
        }
        return AddressPage(id, form);
    }

    [HttpPost("addresses/{id:int}/default")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DefaultAddress(int id, CancellationToken ct)
    {
        var result = await addresses.SetDefaultAsync(id, ct);
        TempData["Toast"] = result.Succeeded ? "Default address changed. Checkout uses it from now on." : result.Errors.First();
        return Redirect("/account/addresses");
    }

    [HttpPost("addresses/{id:int}/remove")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveAddress(int id, CancellationToken ct)
    {
        var result = await addresses.DeleteAsync(id, ct);
        TempData["Toast"] = result.Succeeded ? "Address removed." : result.Errors.First();
        return Redirect("/account/addresses");
    }

    // ---------- Wishlist ----------
    [HttpGet("wishlist")]
    public async Task<IActionResult> Wishlist(CancellationToken ct)
    {
        var ids = await wishlist.GetProductIdsAsync(ct);
        var cards = ids.Count == 0
            ? []
            : (await products.GetCardsAsync(new ProductFilterDto { ProductIds = ids.ToList(), PageSize = 60, Sort = ProductSort.Newest }, ct)).Items;
        Section(AccountSection.Wishlist);
        return View(new AccountWishlistViewModel { Products = mapper.Map<List<ProductCardViewModel>>(cards) });
    }

    // ---------- Profile and password ----------
    [HttpGet("profile")]
    public async Task<IActionResult> Profile(CancellationToken ct)
    {
        var profile = await account.GetProfileAsync(ct);
        return profile is null ? RedirectToAction("Login", "Account") : ProfilePage(profile, mapper.Map<ProfileFormViewModel>(profile), new ChangePasswordViewModel());
    }

    [HttpPost("profile")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile([Bind(Prefix = "Profile")] ProfileFormViewModel form, CancellationToken ct)
    {
        ModelState.ClearValidationState("Password");
        if (ModelState.IsValid)
        {
            var result = await account.UpdateProfileAsync(mapper.Map<UpdateProfileDto>(form), ct);
            if (result.Succeeded)
            {
                TempData["Toast"] = "Your details are saved.";
                return Redirect("/account/profile");
            }
            foreach (var error in result.Errors) ModelState.AddModelError("Profile", error);
        }

        var profile = await account.GetProfileAsync(ct);
        return profile is null ? RedirectToAction("Login", "Account") : ProfilePage(profile, form, new ChangePasswordViewModel());
    }

    [HttpPost("password")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Password([Bind(Prefix = "Password")] ChangePasswordViewModel form, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var result = await account.ChangePasswordAsync(mapper.Map<ChangePasswordDto>(form), ct);
            if (result.Succeeded)
            {
                TempData["Toast"] = "Your password is changed.";
                return Redirect("/account/profile");
            }
            foreach (var error in result.Errors) ModelState.AddModelError("Password", error);
        }

        var profile = await account.GetProfileAsync(ct);
        return profile is null ? RedirectToAction("Login", "Account") : ProfilePage(profile, mapper.Map<ProfileFormViewModel>(profile), form);
    }

    // ---------- Helpers ----------
    private void Section(AccountSection section) => ViewData["AccountSection"] = section;

    private ViewResult AddressPage(int? id, AddressFormViewModel form)
    {
        Section(AccountSection.Addresses);
        return View("Address", new AddressEditPageViewModel { Id = id, Form = form, Provinces = Provinces.ToList() });
    }

    private ViewResult ProfilePage(ProfileDto profile, ProfileFormViewModel form, ChangePasswordViewModel password)
    {
        Section(AccountSection.Profile);
        return View("Profile", new AccountProfilePageViewModel
        {
            Profile = form,
            Password = password,
            Email = profile.Email,
            MemberSinceText = DateDisplay.Date(profile.CreatedAt)
        });
    }
}
