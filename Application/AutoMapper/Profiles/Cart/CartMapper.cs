using Application.ViewModels.Cart;
using AutoMapper;
using Data.Service;
using Domain.Models.Cart;

namespace Application.AutoMapper.Profiles.Cart;

public class CartMapper : Profile
{
    public CartMapper()
    {
        string? language = "en";

        CreateMap<Domain.Models.Cart.Cart, CartProductVM>()
            .ForMember(e => e.Items, s => s.MapFrom(src => src.CartItems.Where(e=> !e.Deleted).OrderByDescending(e=>e.CreatedOnUtc)))
            ;

        CreateMap<CartItem, CartItemVM>()
            .ForMember(e => e.ProductName, s => s.MapFrom(e => language == "ar" ? e.Product.ArName : e.Product.EnName))
            .ForMember(e => e.Picture, s => s.MapFrom(s => s.Product != null && s.Product.Picture != null ? Config.ImageflowS3Key + s.Product.Picture : null))
            .ForMember(e => e.ProductId, s => s.MapFrom(s => s.Product.Id));

    }
}