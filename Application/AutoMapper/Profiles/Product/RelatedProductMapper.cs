using Application.AutoMapper.Localization;
using Application.ViewModels.Category;
using Application.ViewModels.Product;
using AutoMapper;
using Domain.Models.Product;

namespace Application.AutoMapper.Profiles.Product;

public class RelatedProductMapper : Profile
{
    public RelatedProductMapper()
    {
        string? language = "en";
        CreateMap<RelatedProductVM, RelatedProducts>();

        CreateMap<RelatedProducts, RelatedProductVM>()
            .ForMember(e => e.RelatedProductName, s => s.MapFrom(s => s.RelatedProduct.EnName));

        CreateMap<Domain.Models.Product.Product, SelectListVM>()
            .ForMember(dest => dest.Name,
                opt => opt.MapFrom(src => LocalizationMappers.MapLocalizedName(src, language)));

    }
}