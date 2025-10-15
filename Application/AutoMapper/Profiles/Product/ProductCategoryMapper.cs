using Application.AutoMapper.Localization;
using Application.ViewModels.HomePage;
using AutoMapper;
using Data.Service;
using Domain.Models.Product;

namespace Application.AutoMapper.Profiles.Product;

public class ProductCategoryMapper : Profile
{
    public ProductCategoryMapper()
    {
        string? language = "en";
        string? userId = null;

        CreateMap<ProductCategory, SectionProductLightVM>()
            .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s.Product, language)))
            .ForMember(e => e.Id, s => s.MapFrom(s => s.Product.Id))
            .ForMember(e => e.ProductPrice, s => s.MapFrom(p => p.Product.ProductAttributeCombinations.Any(c => c.Published) ? p.Product.Price.LowestProductAttributesCombinePrice: p.Product.Price.ProductPrice))
            .ForMember(e => e.AvailableInStock, s => s.MapFrom(s => s.Product.WarehouseStock.Where(ws => ws.ProductId == s.ProductId)
                .Any(ws => (ws.Product.Published && ws.AvailableQuantity > 0) || (ws.Product.Published && ws.ProductAttributeCombinationId.HasValue))))
            .ForMember(e => e.HasProductAttributesCombine, s => s.MapFrom(p => p.Product.ProductAttributeCombinations.Any(c => c.Published)))
            .ForMember(e => e.Picture, s => s.MapFrom(s => Config.ImageflowS3Key + s.Product.Picture))
            .ForMember(e => e.OldPrice, s => s.MapFrom(s => s.Product.Price.OldPrice))
            .ForMember(e => e.DisableBuyButton, s => s.MapFrom(s => s.Product.DisableBuyButton))
            .ForMember(e => e.DisableFavlistButton, s => s.MapFrom(s => s.Product.DisableFavlistButton))
            .ForMember(e => e.CategoryName, s => s.MapFrom(e => e.Product.ProductCategories.Select(pc => language == "ar" ? pc.Category.ArName : pc.Category.EnName).ToList()))
            .ForMember(e => e.IsFavorite, s => s.MapFrom(e => e.Product.UserFavorites.Any(s => userId != null && s.Product.Id == e.Product.Id && s.UserId == userId)))
            .ForMember(e => e.Rating, s => s.MapFrom(e => Math.Round(e.Product.ProductReviews.Where(r => r.IsApproved).Any() ? e.Product.ProductReviews.Where(r => r.IsApproved).Average(r => r.Rate) : 0, 1)))
            ;

    }
}