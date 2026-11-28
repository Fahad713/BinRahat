using AutoMapper;
using BinRahat.Web.Models.DTOs.Cart;
using BinRahat.Web.Models.DTOs.Order;
using BinRahat.Web.Models.DTOs.Payment;
using BinRahat.Web.Models.Entities.Sales;

namespace BinRahat.Web.Mapping;

/// <summary>Cart lines, orders and their lines (entities ↔ DTOs).</summary>
public class SalesProfile : Profile
{
    public SalesProfile()
    {
        // Cart line: price from the variant (or the product), photo from the variant (or the product's main photo).
        CreateMap<CartItem, CartLineDto>()
            .ForMember(d => d.ItemId, o => o.MapFrom(s => s.Id))
            .ForMember(d => d.ProductId, o => o.MapFrom(s => s.ProductVariant.ProductId))
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.ProductVariant.Product.Name))
            .ForMember(d => d.ProductSlug, o => o.MapFrom(s => s.ProductVariant.Product.Slug))
            .ForMember(d => d.VariantTitle, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.ProductVariant.Title) || s.ProductVariant.Title == "Default" ? null : s.ProductVariant.Title))
            .ForMember(d => d.Sku, o => o.MapFrom(s => s.ProductVariant.Sku))
            .ForMember(d => d.ImageUrl, o => o.MapFrom(s =>
                s.ProductVariant.Image != null && s.ProductVariant.Image.IsActive ? s.ProductVariant.Image.Url
                : s.ProductVariant.Product.Images.Select(i => i.Url).FirstOrDefault()))
            .ForMember(d => d.UnitPrice, o => o.MapFrom(s => s.ProductVariant.Price ?? s.ProductVariant.Product.Price))
            .ForMember(d => d.CompareAtPrice, o => o.MapFrom(s => s.ProductVariant.CompareAtPrice ?? s.ProductVariant.Product.CompareAtPrice))
            .ForMember(d => d.StockQuantity, o => o.MapFrom(s => s.ProductVariant.StockQuantity))
            .ForMember(d => d.LineTotal, o => o.Ignore())
            .ForMember(d => d.MaxQuantity, o => o.Ignore())
            .ForMember(d => d.IsAvailable, o => o.Ignore());

        // Checkout form → order (contact details double as the delivery contact).
        CreateMap<PlaceOrderDto, Order>(MemberList.None)
            .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.FullName.Trim()))
            .ForMember(d => d.Email, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.Email) ? null : s.Email.Trim()))
            .ForMember(d => d.Phone, o => o.MapFrom(s => s.Phone))
            .ForMember(d => d.ShippingFullName, o => o.MapFrom(s => s.FullName.Trim()))
            .ForMember(d => d.ShippingPhone, o => o.MapFrom(s => s.Phone))
            .ForMember(d => d.ShippingAddressLine1, o => o.MapFrom(s => s.AddressLine1.Trim()))
            .ForMember(d => d.ShippingAddressLine2, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.AddressLine2) ? null : s.AddressLine2.Trim()))
            .ForMember(d => d.ShippingCity, o => o.MapFrom(s => s.City.Trim()))
            .ForMember(d => d.ShippingProvince, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.Province) ? null : s.Province.Trim()))
            .ForMember(d => d.ShippingPostalCode, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.PostalCode) ? null : s.PostalCode.Trim()))
            .ForMember(d => d.PaymentMethod, o => o.MapFrom(s => s.PaymentMethod))
            .ForMember(d => d.CustomerNote, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.CustomerNote) ? null : s.CustomerNote.Trim()));

        // Cart line → order line (name, SKU and price are snapshots).
        CreateMap<CartLineDto, OrderItem>()
            .IgnoreBaseEntityMembers()
            .ForMember(d => d.OrderId, o => o.Ignore())
            .ForMember(d => d.Order, o => o.Ignore())
            .ForMember(d => d.ProductVariant, o => o.Ignore())
            .ForMember(d => d.Sku, o => o.MapFrom(s => s.Sku));

        CreateMap<OrderItem, OrderLineDto>();
        CreateMap<OrderStatusHistory, OrderHistoryDto>();

        CreateMap<Order, OrderDetailDto>()
            .ForMember(d => d.Lines, o => o.MapFrom(s => s.Items))
            .ForMember(d => d.History, o => o.MapFrom(s => s.StatusHistory));

        CreateMap<Order, OrderSummaryDto>()
            .ForMember(d => d.ItemCount, o => o.MapFrom(s => s.Items.Sum(i => i.Quantity)));

        // Order → payment request for the gateway.
        CreateMap<Order, PaymentRequestDto>()
            .ForMember(d => d.OrderId, o => o.MapFrom(s => s.Id))
            .ForMember(d => d.Method, o => o.MapFrom(s => s.PaymentMethod))
            .ForMember(d => d.Amount, o => o.MapFrom(s => s.GrandTotal))
            .ForMember(d => d.CustomerEmail, o => o.MapFrom(s => s.Email))
            .ForMember(d => d.CustomerPhone, o => o.MapFrom(s => s.Phone))
            .ForMember(d => d.Description, o => o.MapFrom(s => $"Bin Rahat order {s.OrderNumber}"))
            .ForMember(d => d.TransactionReference, o => o.Ignore());
    }
}
