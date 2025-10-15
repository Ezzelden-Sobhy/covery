using Application.AutoMapper.Localization;
using Application.ViewModels;
using Application.ViewModels.Block;
using AutoMapper;

namespace Application.AutoMapper.Profiles.Block;

public class BlockMapper : Profile
{
    public BlockMapper()
    {
        string? language = "en";
        CreateMap<Domain.Models.Block, BlockVM>()
            .ForMember(e => e.Name, s => s.MapFrom(s => language == "ar" ? s.ArName : s.EnName))
            .ForMember(e => e.Content, s => s.MapFrom(s => language == "ar" ? s.ArContent : s.EnContent))
            ;

        CreateMap<Domain.Models.Block, BlockLightVM>()
            .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)))
            .ForMember(e => e.Description,
                s => s.MapFrom(s => LocalizationMappers.MapLocalizedDescription(s, language)))
            .ForMember(e => e.Content, s => s.MapFrom(s => LocalizationMappers.MapLocalizedContent(s, language)))
            .ForMember(e => e.Picture, s => s.MapFrom(s => LocalizationMappers.MapLocalizedImage(s, language)))
            ;
    }
}