using Application.ViewModels.Warehouse;
using AutoMapper;
using Domain.Models.Warehouse;

namespace Application.AutoMapper.Profiles.Warehouse;

public class WarehouseStockMapper : Profile
{
    public WarehouseStockMapper()
    {
        CreateMap<WarehouseStock, WarehouseStockDto>()
            .ForMember(e => e.OdooProductId,
                s => s.MapFrom(src => src.Product != null ? src.Product.OdooProductId : null))
            .ForMember(e => e.ProductName, s => s.MapFrom(src => src.Product != null ? src.Product.EnName : null))
            .ForMember(e => e.Published,
                s => s.MapFrom(src =>
                    src.ProductAttributeCombination != null ? src.ProductAttributeCombination.Published : false))
            .ForMember(e => e.CombinationValuesNames,
                s => s.MapFrom(src =>
                    src.ProductAttributeCombination != null
                        ? src.ProductAttributeCombination.CombinationValuesNames
                        : null))
            .ForMember(e => e.OdooVariantId,
                s => s.MapFrom(src =>
                    src.ProductAttributeCombination != null ? src.ProductAttributeCombination.VariantId : null))
            .ForMember(e => e.OdooSKU,
                s => s.MapFrom(src =>
                    src.ProductAttributeCombination != null ? src.ProductAttributeCombination.SKU : null))
            .ForMember(e => e.Price,
                s => s.MapFrom(src =>
                    src.ProductAttributeCombinationId != null
                        ? src.ProductAttributeCombination.Price
                        : (src.Product != null && src.Product.Price != null ? src.Product.Price.ProductPrice : 0)))
            .ForMember(e => e.Published,
                s => s.MapFrom(src =>
                    src.ProductAttributeCombinationId != null
                        ? src.ProductAttributeCombination.Published
                        : (src.Product != null ? src.Product.Published : false)))
            .ReverseMap();

    }
}