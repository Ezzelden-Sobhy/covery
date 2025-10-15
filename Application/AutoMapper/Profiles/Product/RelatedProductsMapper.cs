using Application.AutoMapper.Localization;
using Application.ViewModels.HomePage;
using AutoMapper;
using Data.Service;
using Domain.Models.Product;

namespace Application.AutoMapper.Profiles.Product;

public class RelatedProductsMapper : Profile
{
    public RelatedProductsMapper()
    {
        string? language = "en";
        string? userId = null;
        
           CreateMap<RelatedProducts, SectionProductLightVM>()
                    .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s.RelatedProduct, language)))
                    .ForMember(e => e.Id, s => s.MapFrom(s => s.RelatedProduct.Id))
                .ForMember(e => e.ProductPrice, s => s.MapFrom(p => p.RelatedProduct.ProductAttributeCombinations.Any(c => c.Published) ? p.RelatedProduct.Price.LowestProductAttributesCombinePrice : p.RelatedProduct.Price.ProductPrice))
                    .ForMember(e => e.AvailableInStock, s => s.MapFrom(s => s.RelatedProduct.WarehouseStock.Where(ws => ws.ProductId == s.RelatedProductId)
             .Any(ws => (ws.Product.Published && ws.AvailableQuantity > 0) || (ws.Product.Published && ws.ProductAttributeCombinationId.HasValue))))
                 .ForMember(e => e.HasProductAttributesCombine, s => s.MapFrom(p =>  p.RelatedProduct.ProductAttributeCombinations.Any(c => c.Published)))
                     .ForMember(e => e.Picture, s => s.MapFrom(s => Config.ImageflowS3Key + s.RelatedProduct.Picture))
                     .ForMember(e => e.OldPrice, s => s.MapFrom(s => s.RelatedProduct.Price.OldPrice))
                     .ForMember(e => e.DisableBuyButton, s => s.MapFrom(s => s.RelatedProduct.DisableBuyButton))
                    .ForMember(e => e.DisableFavlistButton, s => s.MapFrom(s => s.RelatedProduct.DisableFavlistButton))
                    .ForMember(e => e.CategoryName, s => s.MapFrom(e => e.RelatedProduct.ProductCategories.Select(pc => language == "ar" ? pc.Category.ArName : pc.Category.EnName).ToList()))
                    .ForMember(e => e.IsFavorite, s => s.MapFrom(e => e.RelatedProduct.UserFavorites.Any(s => userId != null && s.Product.Id == e.RelatedProduct.Id && s.UserId == userId)))
                     .ForMember(e => e.Rating, s => s.MapFrom(e => Math.Round(e.RelatedProduct.ProductReviews.Where(r => r.IsApproved).Any() ? e.RelatedProduct.ProductReviews.Where(r => r.IsApproved).Average(r => r.Rate) : 0, 1))) ;



    }
}