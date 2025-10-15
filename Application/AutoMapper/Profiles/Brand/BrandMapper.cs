using Application.AutoMapper.Localization;
using Application.ViewModels;
using Application.ViewModels.Category;
using AutoMapper;

namespace Application.AutoMapper.Profiles.Brand;

public class BrandMapper : Profile
{
    public BrandMapper()
    {
        string? language = "en";
        CreateMap<Domain.Models.Brand, BrandVM>().ReverseMap();

        CreateMap<Domain.Models.Brand, SelectListVM>().ForMember(e => e.Name,
            s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)));

    }
}