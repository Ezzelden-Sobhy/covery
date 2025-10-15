using Application.AutoMapper.Localization;
using Application.ViewModels.Category;
using Application.ViewModels.Product;
using Application.ViewModels.Tag;
using AutoMapper;
using Domain.Models.Product;

namespace Application.AutoMapper.Profiles.Tag;

public class TagMapper : Profile
{
    public TagMapper()
    {
        string? language = "en";
        CreateMap<Domain.Models.Tag, TagVM>().ReverseMap();

        CreateMap<Domain.Models.Tag, SelectListVM>().ForMember(e => e.Name,
            s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)));

        
        CreateMap<ProductTag, ProductTagVM>().ReverseMap();

    }
}