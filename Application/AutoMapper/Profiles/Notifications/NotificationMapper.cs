using Application.ViewModels;
using Application.ViewModels.CustomNotification;
using AutoMapper;
using Domain.Models;
using Domain.Models.Constants;

namespace Application.AutoMapper.Profiles.Notifications;

public class NotificationMapper : Profile
{
    public NotificationMapper()
    { 
        string? language = "en";
        CreateMap<CustomNotification, CustomNotificationVM>()
            .ReverseMap();
        
        CreateMap<UserNotification, NotificationDto>()
            .ForMember(e => e.Title,
                s => s.MapFrom(s => language == Languages.ArabicLanguage ? s.ArTitle : s.EnTitle))
            .ForMember(e => e.Content,
                s => s.MapFrom(s => language == Languages.ArabicLanguage ? s.ArMessage : s.EnMessage))
            .ForMember(e => e.CreatedAt, s => s.MapFrom(s => s.CreatedOnUtc))
            ;

    }
}