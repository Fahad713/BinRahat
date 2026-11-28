using AutoMapper;
using BinRahat.Web.Models.DTOs.Notification;
using BinRahat.Web.Models.Entities.Settings;
using BinRahat.Web.Models.Enums;

namespace BinRahat.Web.Mapping;

public class NotificationProfile : Profile
{
    public NotificationProfile()
    {
        // Generic request → channel-specific message
        CreateMap<NotificationRequestDto, EmailMessageDto>()
            .ForMember(d => d.To, o => o.MapFrom(s => s.Recipient))
            .ForMember(d => d.ToName, o => o.MapFrom(s => s.RecipientName))
            .ForMember(d => d.Subject, o => o.MapFrom(s => s.Subject ?? string.Empty))
            .ForMember(d => d.HtmlBody, o => o.MapFrom(s => s.Body))
            .ForMember(d => d.TextBody, o => o.Ignore())
            .ForMember(d => d.ReplyTo, o => o.Ignore());

        CreateMap<NotificationRequestDto, SmsMessageDto>()
            .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.Recipient))
            .ForMember(d => d.Message, o => o.MapFrom(s => s.Body));

        // Messages → log rows (status/provider/error are filled from the send result)
        CreateMap<EmailMessageDto, NotificationLog>()
            .IgnoreBaseEntityMembers()
            .ForMember(d => d.Channel, o => o.MapFrom(_ => NotificationChannel.Email))
            .ForMember(d => d.Recipient, o => o.MapFrom(s => s.To))
            .ForMember(d => d.Body, o => o.MapFrom(s => s.HtmlBody))
            .ForMember(d => d.Status, o => o.Ignore())
            .ForMember(d => d.Provider, o => o.Ignore())
            .ForMember(d => d.Error, o => o.Ignore());

        CreateMap<SmsMessageDto, NotificationLog>()
            .IgnoreBaseEntityMembers()
            .ForMember(d => d.Channel, o => o.MapFrom(_ => NotificationChannel.Sms))
            .ForMember(d => d.Recipient, o => o.MapFrom(s => s.PhoneNumber))
            .ForMember(d => d.Subject, o => o.Ignore())
            .ForMember(d => d.Body, o => o.MapFrom(s => s.Message))
            .ForMember(d => d.Status, o => o.Ignore())
            .ForMember(d => d.Provider, o => o.Ignore())
            .ForMember(d => d.Error, o => o.Ignore());

        // Send result → log row (applied on top of the message map)
        CreateMap<NotificationResultDto, NotificationLog>(MemberList.None)
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status))
            .ForMember(d => d.Provider, o => o.MapFrom(s => s.Provider))
            .ForMember(d => d.Error, o => o.MapFrom(s => s.Error));
    }
}
