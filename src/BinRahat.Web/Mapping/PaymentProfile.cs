using AutoMapper;
using BinRahat.Web.Models.DTOs.Payment;
using BinRahat.Web.Models.Entities.Sales;
using BinRahat.Web.Models.Enums;
using BinRahat.Web.Services.Interfaces;

namespace BinRahat.Web.Mapping;

public class PaymentProfile : Profile
{
    public PaymentProfile()
    {
        CreateMap<IPaymentGateway, PaymentMethodOptionDto>();

        CreateMap<PaymentRequestDto, PaymentTransaction>()
            .IgnoreBaseEntityMembers()
            .ForMember(d => d.Status, o => o.MapFrom(_ => PaymentStatus.Pending))
            .ForMember(d => d.ProviderTransactionId, o => o.Ignore())
            .ForMember(d => d.ProviderResponseCode, o => o.Ignore())
            .ForMember(d => d.ProviderResponseMessage, o => o.Ignore())
            .ForMember(d => d.RequestPayload, o => o.Ignore())
            .ForMember(d => d.ResponsePayload, o => o.Ignore())
            .ForMember(d => d.IsSandbox, o => o.Ignore())
            .ForMember(d => d.CompletedAt, o => o.Ignore())
            .ForMember(d => d.Order, o => o.Ignore());

        // Gateway callback → transaction (Patch: only these fields change)
        CreateMap<PaymentCallbackResultDto, PaymentTransaction>(MemberList.None)
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status))
            .ForMember(d => d.ProviderTransactionId, o => o.MapFrom(s => s.ProviderTransactionId))
            .ForMember(d => d.ProviderResponseCode, o => o.MapFrom(s => s.ResponseCode))
            .ForMember(d => d.ProviderResponseMessage, o => o.MapFrom(s => s.ResponseMessage));
    }
}
