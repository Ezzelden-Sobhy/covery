using Application.AutoMapper.Localization;
using Application.ViewModels.Category;
using AutoMapper;
using Domain.Models.Category;

namespace Application.AutoMapper.Profiles.Tax;

public class TaxCategoryMapper : Profile
{
    public TaxCategoryMapper()
    {
        string? language = "en";
        CreateMap<TaxCategory, TaxCategoryVM>();
        CreateMap<TaxCategoryVM, TaxCategory>();
        CreateMap<TaxCategory, SelectListVM>().ForMember(e => e.Name,
            s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)));

    }
}