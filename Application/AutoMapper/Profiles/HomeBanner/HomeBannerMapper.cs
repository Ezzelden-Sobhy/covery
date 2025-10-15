using Application.AutoMapper.Localization;
using Application.ViewModels.HomePage;
using AutoMapper;
using Data.Service;
using Domain.Models.Banner;

namespace Application.AutoMapper.Profiles.HomeBanner;

public class HomeBannerMapper : Profile
{
    public HomeBannerMapper()
    {
        string? language = "en";
        CreateMap<Banner, BannerVM>().ReverseMap();

        CreateMap<Banner, BannerLightVM>()
            .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)))
            .ForMember(e => e.Picture,
                s => s.MapFrom(s => Config.ImageflowS3Key + LocalizationMappers.MapLocalizedImage(s, language)))
            .ForMember(e => e.MobilePicture,
                s => s.MapFrom(s =>
                    language == "ar"
                        ? Config.ImageflowS3Key + s.MobileArPicture
                        : Config.ImageflowS3Key + s.MobileEnPicture));

    }
}