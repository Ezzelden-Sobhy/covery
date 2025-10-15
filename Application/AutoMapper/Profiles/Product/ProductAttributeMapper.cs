using Application.AutoMapper.Localization;
using Application.ViewModels.Attributes;
using Application.ViewModels.Category;
using AutoMapper;
using Domain.Models.ProductAttributes;

namespace Application.AutoMapper.Profiles.Product;

public class ProductAttributeMapper : Profile
{
    public ProductAttributeMapper()
    {
        string language = "en";
        CreateMap<ProductAttribute, ProductAttributeVM>().ReverseMap();

        CreateMap<ProductAttribute, SelectListVM>()
            .ForMember(dest => dest.Name,
                opt => opt.MapFrom(src => LocalizationMappers.MapLocalizedName(src, "en")));

        CreateMap<PredefinedProductAttributeValue, PredefinedProductAttributeValueVM>().ReverseMap();


        CreateMap<ProductAttributeMapping, ProductAttributeMappingVM>()
            .ForMember(e => e.AttributeName,
                s => s.MapFrom(s => s.ProductAttribute != null ? s.ProductAttribute.EnName : null))
            .ReverseMap();


        CreateMap<ProductAttributeValue, ProductAttributeValueDto>()
            .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)))
            ;


        CreateMap<ProductAttributeValue, ProductAttributeValueVM>()
            .ReverseMap();


        CreateMap<ProductAttributeMapping, ProductAttributeMappingDto>()
            .ForMember(s => s.Id, s => s.MapFrom(src => src.ProductAttributeId))
            .ForMember(s => s.Name,
                s => s.MapFrom(src => language == "ar" ? src.ProductAttribute.ArName : src.ProductAttribute.EnName))
            .ForMember(s => s.AttributeType, s => s.MapFrom(src => src.AttributeType))
            .ForMember(e => e.AttributeValues,
                s => s.MapFrom(r =>
                    r.AttributeValues.Where(e => !e.Hidden && !e.Deleted).OrderBy(e => e.DisplayOrder)));

        CreateMap<ProductAttributeValue, ProductAttributeValueDto>()
            .ForMember(s => s.Name, s => s.MapFrom(src => language == "ar" ? src.ArName : src.EnName))
            .ForMember(s => s.Id, s => s.MapFrom(src => src.Id))
            .ForMember(s => s.Color, s => s.MapFrom(src => src.Color))
            .ForMember(s => s.Price, s => s.MapFrom(src => src.Price))
            .ForMember(s => s.IsPreSelected, s => s.MapFrom(src => src.IsPreSelected))
            .ForMember(s => s.Picture, s => s.MapFrom(src => src.Picture));


        CreateMap<ProductAttributeMapping, ProductAttributeFilterMappingDto>()
            .ForMember(s => s.Id, s => s.MapFrom(src => src.ProductAttributeId))
            .ForMember(s => s.Name,
                s => s.MapFrom(src => language == "ar" ? src.ProductAttribute.ArName : src.ProductAttribute.EnName))
            .ForMember(s => s.ArName, s => s.MapFrom(src => src.ProductAttribute.ArName))
            .ForMember(s => s.EnName, s => s.MapFrom(src => src.ProductAttribute.EnName))
            .ForMember(e => e.AttributeValues,
                s => s.MapFrom(r =>
                    r.AttributeValues.Where(e => !e.Hidden && !e.Deleted).OrderBy(e => e.DisplayOrder)));

        CreateMap<ProductAttributeValue, ProductAttributeValueFilterDto>()
            .ForMember(s => s.Name, s => s.MapFrom(src => language == "ar" ? src.ArName : src.EnName))
            .ForMember(s => s.ArName, s => s.MapFrom(src => src.ArName))
            .ForMember(s => s.EnName, s => s.MapFrom(src => src.EnName))
            .ForMember(s => s.Id, s => s.MapFrom(src => src.Id));
    }
}