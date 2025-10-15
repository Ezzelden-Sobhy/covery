using Application.AutoMapper.Localization;
using Application.ViewModels.AboutUs;
using AutoMapper;

namespace Application.AutoMapper.Profiles.AboutUs;

public class AboutUsMapper : Profile
{
    public AboutUsMapper()
    {
        string? language = "en";
        CreateMap<Domain.Models.AboutUs, AboutUsVM>()
            .ReverseMap();


        CreateMap<Domain.Models.AboutUs, AboutUsWebVM>()
            .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)))
            .ForMember(e => e.Description,
                s => s.MapFrom(s => LocalizationMappers.MapLocalizedDescription(s, language)))
            .ForMember(e => e.Content, s => s.MapFrom(s => LocalizationMappers.MapLocalizedContent(s, language)))
            ;

    }
}