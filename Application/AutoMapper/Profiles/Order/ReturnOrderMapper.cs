using AutoMapper;
using Data.Service;
using Domain.Models.Order.Return;

namespace Application.AutoMapper.Profiles.Order;

public class ReturnOrderMapper : Profile
{
    public ReturnOrderMapper()
    {
        string? language = "en";
        
        CreateMap<ReturnOrder, ReturnOrderVM>()
            .ForMember(e => e.Items,
                s => s.MapFrom(src => src.Items.Where(e => !e.Deleted).OrderByDescending(e => e.CreatedOnUtc)))
            ;


        CreateMap<ReturnOrderItem, ReturnOrderItemVM>()
            .ForMember(e => e.ProductName,
                s => s.MapFrom(e => language == "ar" ? e.OrderItem.Product.ArName : e.OrderItem.Product.EnName))
            .ForMember(e => e.Picture,
                s => s.MapFrom(s =>
                    s.OrderItem != null && s.OrderItem.Product.Picture != null
                        ? Config.ImageflowS3Key + s.OrderItem.Product.Picture
                        : null))
            .ForMember(e => e.ProductId, s => s.MapFrom(s => s.OrderItem.Product.Id))
            .ForMember(e => e.CategoryName,
                s => s.MapFrom(e =>
                    e.OrderItem.Product.ProductCategories
                        .Select(pc => language == "ar" ? pc.Category.ArName : pc.Category.EnName).ToList()))
            .ForMember(e => e.CombinationValuesNames,
                s => s.MapFrom(s =>
                    s.OrderItem.ProductAttributeCombination != null
                        ? s.OrderItem.ProductAttributeCombination.CombinationValuesNames
                        : null))
            ;
        
        
        CreateMap<ReturnOrder, ReturnOrderDatatable>()
            .ForMember(d => d.ReturnItemCount,
                o => o.MapFrom(src => src.Items.Sum(i => i.QuantityRequested)));

    }
}