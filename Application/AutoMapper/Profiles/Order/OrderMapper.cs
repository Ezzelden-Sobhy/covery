using Application.DTO.Order;
using Application.ViewModels.Order;
using AutoMapper;
using Data.Service;
using Domain.Models.Order;

namespace Application.AutoMapper.Profiles.Order;

public class OrderMapper : Profile
{
    public OrderMapper()
    {
        string? language = "en";
        int? returnOrderDuration = 0;
        
          CreateMap<Domain.Models.Order.Order, OrderDto>()
                .ForMember(e => e.Items,
                    s => s.MapFrom(src => src.OrderItems.Where(e => !e.Deleted).OrderByDescending(e => e.CreatedOnUtc)))
                ;
            CreateMap<Domain.Models.Order.Order, UserOrdersVM>()
                .ForMember(e => e.ReturnOrderDuration,
                    s => s.MapFrom(src => returnOrderDuration))
                .ForMember(e => e.Items,
                    s => s.MapFrom(src =>
                        src.OrderItems.Where(e => !e.Deleted).OrderByDescending(e => e.CreatedOnUtc)));


            CreateMap<Domain.Models.Order.Order, OrderVM>()
                .ForMember(e => e.Items,
                    s => s.MapFrom(src => src.OrderItems.Where(e => !e.Deleted).OrderByDescending(e => e.CreatedOnUtc)))
                .ForMember(dest => dest.AllowReturn,
                    opt => opt.MapFrom(src =>
                        src.OrderItems.Any(oi => !oi.Deleted && oi.AllowToReturn)))
                ;


            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(e => e.ProductName,
                    s => s.MapFrom(e => language == "ar" ? e.Product.ArName : e.Product.EnName))
                .ForMember(e => e.Picture,
                    s => s.MapFrom(s =>
                        s.Product != null && s.Product.Picture != null
                            ? Config.ImageflowS3Key + s.Product.Picture
                            : null))
                .ForMember(e => e.ProductId, s => s.MapFrom(s => s.Product.Id))
                .ForMember(e => e.CategoryName,
                    s => s.MapFrom(e =>
                        e.Product.ProductCategories
                            .Select(pc => language == "ar" ? pc.Category.ArName : pc.Category.EnName).ToList()))
                .ForMember(e => e.CombinationValuesNames,
                    s => s.MapFrom(s =>
                        s.ProductAttributeCombination != null
                            ? s.ProductAttributeCombination.CombinationValuesNames
                            : null))
                .ForMember(e => e.HasHistory,
                    s => s.MapFrom(s => s.ReturnOrderItem != null ? s.ReturnOrderItem.Any() : false))
                
                .ForMember(e => e.Reviewed,
                    s => s.MapFrom(s => (s.ProductReview != null &&  !s.ProductReview.IsRejected)))
                
                ;
            
            CreateMap<Domain.Models.Order.Order, OrderDataTable>()
                .ForMember(e => e.CreatedBy,
                    s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.UserInfo.FullName : null))
                .ForMember(e => e.MobileNumber,
                    s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.UserInfo.Mobile : null))
                .ForMember(e => e.CityName,
                    s => s.MapFrom(s => s.UserAddress.City != null ? s.UserAddress.City.EnName : null))
                .ForMember(e => e.CountryName,
                    s => s.MapFrom(s => s.UserAddress.City != null ? s.UserAddress.City.State.EnName : null))
                .ForMember(e => e.Area, s => s.MapFrom(s => s.UserAddress != null ? s.UserAddress.Area : null))
                .ForMember(e => e.Building, s => s.MapFrom(s => s.UserAddress != null ? s.UserAddress.Building : null))
                .ForMember(e => e.AddressType, s => s.MapFrom(s => s.UserAddress != null ? s.UserAddress.AddressType : null))

                ;

    }
}