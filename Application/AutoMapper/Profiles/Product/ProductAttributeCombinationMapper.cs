using Application.ViewModels.Attributes;
using Application.ViewModels.Warehouse;
using AutoMapper;
using Domain.Models.AttributeCombination;

namespace Application.AutoMapper.Profiles.Product;

public class ProductAttributeCombinationMapper : Profile
{
    public ProductAttributeCombinationMapper()
    {
        CreateMap<ProductAttributeCombination, ProductAttributeCombinationViewModel>()
            .ForMember(dest => dest.SelectedAttributeValueIds,
                opt => opt.MapFrom(src => src.CombinationValues.Select(cv => cv.ProductAttributeValueId).ToList()))
            .ReverseMap()
            .ForMember(dest => dest.CombinationValues,
                opt => opt.Ignore()); // We'll handle CombinationValues manually

        CreateMap<ProductAttributeCombination, WarehouseStockDto>()
            .ForMember(e => e.ProductId, s => s.MapFrom(src => src.ProductId))
            .ForMember(e => e.ProductAttributeCombinationId, s => s.MapFrom(src => src.Id))
            .ForMember(e => e.ProductName, s => s.MapFrom(src => src.Product.EnName))
            .ForMember(e => e.CombinationValuesNames, s => s.MapFrom(src => src.CombinationValuesNames))
            .ForMember(e => e.Price, s => s.MapFrom(src => src.Price))
            .ForMember(e => e.Published,
                s => s.MapFrom(src =>
                    src.Id != null ? src.Published : (src.Product != null ? src.Product.Published : false)))
            ;
    }
}