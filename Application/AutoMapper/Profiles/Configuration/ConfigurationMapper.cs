using AutoMapper;
using Data.Service;
using Domain.Models;

namespace Application.AutoMapper.Profiles.Configuration;

public class ConfigurationMapper : Profile
{
    public ConfigurationMapper()
    {
        
        string? language = "en";
        CreateMap<Domain.Models.Configuration, ConfigurationVM>()
            .ForMember(e => e.Name, s => s.MapFrom(s => language == "ar" ? s.ArName : s.EnName))
            .ForMember(e => e.MetaDescription,
                s => s.MapFrom(s => language == "ar" ? s.ArMetaDescription : s.EnMetaDescription))
            .ForMember(e => e.Keywords, s => s.MapFrom(s => language == "ar" ? s.ArKeywords : s.EnKeywords))
            .ForMember(e => e.SocialPicture,
                s => s.MapFrom(s => s.SocialPicture != null ? $"/{s.SocialPicture}" : null));


        CreateMap<Domain.Models.Configuration, ConfigSearchForAllCategories>();
        
        CreateMap<Domain.Models.Configuration, ConfigurationLightVM>()
            .ForMember(e => e.FooterBrief,
                s => s.MapFrom(s => language == "ar" ? s.ArFooterBrief : s.EnFooterBrief))
            .ForMember(e => e.Location, s => s.MapFrom(s => language == "ar" ? s.ArLocation : s.Location))
            .ForMember(e => e.LoginBanner, s => s.MapFrom(s => Config.ImageflowS3Key + s.LoginBanner))
            .ForMember(e => e.SignUpBanner, s => s.MapFrom(s => Config.ImageflowS3Key + s.SignUpBanner));

    }
}