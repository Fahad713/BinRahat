using BinRahat.Web.Mapping;
using BinRahat.Web.Models.DTOs.Cart;
using BinRahat.Web.Models.ViewModels.Cart;

namespace BinRahat.Tests;

/// <summary>CartViewProfile: the cart DTO becomes the drawer / cart page ViewModel with ready-to-show text.</summary>
public class CartViewMappingTests
{
    private static CartDto Cart() => new()
    {
        CartId = 3,
        Lines =
        [
            new()
            {
                ItemId = 11, ProductId = 7, ProductVariantId = 101, ProductName = "Heritage Chronograph", ProductSlug = "heritage-chronograph",
                VariantTitle = "Brown / M", ImageUrl = "/images/sample/a.svg", UnitPrice = 42900, CompareAtPrice = 48500,
                Quantity = 2, LineTotal = 85800, StockQuantity = 3, MaxQuantity = 3, IsAvailable = true
            },
            new()
            {
                ItemId = 12, ProductId = 8, ProductVariantId = 200, ProductName = "Linen Kurta", ProductSlug = "linen-kurta",
                VariantTitle = "Default", ImageUrl = null, UnitPrice = 6500, CompareAtPrice = 6500,
                Quantity = 1, LineTotal = 6500, StockQuantity = 0, MaxQuantity = 0, IsAvailable = false
            }
        ],
        ItemCount = 3,
        Subtotal = 92300,
        DiscountCode = "WELCOME10",
        DiscountTotal = 9230,
        ShippingFee = 0,
        FreeShippingAbove = 10000,
        AmountToFreeShipping = 0,
        GrandTotal = 83070,
        Warnings = ["Only 3 left, quantity reduced."]
    };

    [Fact]
    public void Maps_cart_totals_to_money_text()
    {
        var vm = TestHelpers.CreateMapper().Map<CartViewModel>(Cart());

        Assert.Equal(3, vm.ItemCount);
        Assert.Equal("Rs 92,300", vm.SubtotalText);
        Assert.Equal("WELCOME10", vm.DiscountCode);
        Assert.True(vm.HasDiscount);
        Assert.Equal("Rs 9,230", vm.DiscountTotalText);
        Assert.Equal("Free", vm.ShippingText);
        Assert.True(vm.IsFreeShipping);
        Assert.True(vm.HasFreeShippingOffer);
        Assert.Equal("Rs 10,000", vm.FreeShippingAboveText);
        Assert.Null(vm.AmountToFreeShippingText);
        Assert.Equal(100, vm.FreeShippingPercent);
        Assert.Equal("Rs 83,070", vm.GrandTotalText);
        Assert.Single(vm.Warnings);
        Assert.False(vm.IsEmpty);
        Assert.False(vm.CanCheckout);
        Assert.True(vm.HasUnavailableItems);
    }

    [Fact]
    public void Maps_lines_with_product_url_prices_and_image_fallback()
    {
        var vm = TestHelpers.CreateMapper().Map<CartViewModel>(Cart());
        var watch = vm.Lines[0];
        var kurta = vm.Lines[1];

        Assert.Equal("/products/heritage-chronograph", watch.ProductUrl);
        Assert.Equal("/images/sample/a.svg", watch.ImageUrl);
        Assert.Equal("Brown / M", watch.VariantTitle);
        Assert.Equal("Rs 42,900", watch.UnitPriceText);
        Assert.Equal("Rs 48,500", watch.CompareAtPriceText);
        Assert.Equal("Rs 85,800", watch.LineTotalText);
        Assert.True(watch.CanDecrease);
        Assert.True(watch.CanIncrease);

        Assert.Equal(CatalogViewProfile.PlaceholderImage, kurta.ImageUrl);
        Assert.Null(kurta.VariantTitle);
        Assert.Null(kurta.CompareAtPriceText);
        Assert.Equal(1, kurta.MaxQuantity);
        Assert.False(kurta.CanDecrease);
        Assert.False(kurta.CanIncrease);
        Assert.False(kurta.IsAvailable);
    }

    [Fact]
    public void Shows_delivery_fee_and_progress_until_free_delivery()
    {
        var dto = new CartDto
        {
            Lines = [new() { ItemId = 1, ProductName = "Wallet", ProductSlug = "wallet", UnitPrice = 2500, Quantity = 1, LineTotal = 2500, MaxQuantity = 10, IsAvailable = true }],
            ItemCount = 1,
            Subtotal = 2500,
            ShippingFee = 250,
            FreeShippingAbove = 10000,
            AmountToFreeShipping = 7500,
            GrandTotal = 2750
        };

        var vm = TestHelpers.CreateMapper().Map<CartViewModel>(dto);

        Assert.Equal("Rs 250", vm.ShippingText);
        Assert.False(vm.IsFreeShipping);
        Assert.Equal("Rs 7,500", vm.AmountToFreeShippingText);
        Assert.Equal(25, vm.FreeShippingPercent);
        Assert.False(vm.HasDiscount);
        Assert.Null(vm.DiscountCode);
        Assert.True(vm.CanCheckout);
        Assert.False(vm.Lines[0].CanDecrease);
    }

    [Fact]
    public void Empty_cart_and_no_free_delivery_offer()
    {
        var vm = TestHelpers.CreateMapper().Map<CartViewModel>(new CartDto { ShippingFee = 250 });

        Assert.True(vm.IsEmpty);
        Assert.False(vm.CanCheckout);
        Assert.False(vm.HasFreeShippingOffer);
        Assert.Null(vm.FreeShippingAboveText);
        Assert.Null(vm.AmountToFreeShippingText);
        Assert.Equal(0, vm.FreeShippingPercent);
    }
}
