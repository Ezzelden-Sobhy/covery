using Application.AutoMapper.Localization;
using Application.ViewModels;
using Application.ViewModels.Category;
using Application.ViewModels.HomePage;
using AutoMapper;
using Data.Service;
using Domain.Models.Sections;

namespace Application.AutoMapper.Profiles.Section;

public class SectionProductMapper : Profile
{
    public SectionProductMapper()
    {
        string language = "en";
        CreateMap<SectionProductVM, SectionProduct>();

        CreateMap<SectionProduct, SectionProductVM>()
            .ForMember(e => e.ProductName, s => s.MapFrom(s => s.Product != null ? s.Product.EnName : null));


        CreateMap<SectionProduct, SectionProductLightVM>()
            .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s.Product, language)))
            .ForMember(e => e.Id, s => s.MapFrom(s => s.Product.Id))
            .ForMember(e => e.ProductPrice,
                s => s.MapFrom(p =>
                    p.Product.ProductAttributeCombinations.Any(c => c.Published)
                        ? p.Product.Price.LowestProductAttributesCombinePrice
                        : p.Product.Price.ProductPrice))
            .ForMember(e => e.HasProductAttributesCombine,
                s => s.MapFrom(p => p.Product.ProductAttributeCombinations.Any(c => c.Published)))
            .ForMember(e => e.AvailableInStock, s => s.MapFrom(s => s.Product.WarehouseStock
                .Where(ws => ws.ProductId == s.ProductId)
                .Any(ws => (ws.Product.Published && ws.AvailableQuantity > 0) ||
                           (ws.Product.Published && ws.ProductAttributeCombinationId.HasValue))))
            .ForMember(e => e.Picture, s => s.MapFrom(s =>s.Product != null && s.Product.Picture != null ? Config.ImageflowS3Key + s.Product.Picture :null))
            .ForMember(e => e.OldPrice, s => s.MapFrom(s => s.Product.Price.OldPrice))
            .ForMember(e => e.DisableBuyButton, s => s.MapFrom(s => s.Product.DisableBuyButton))
            .ForMember(e => e.DisableFavlistButton, s => s.MapFrom(s => s.Product.DisableFavlistButton))
            .ForMember(e => e.CategoryName,
                s => s.MapFrom(e =>
                    e.Product.ProductCategories
                        .Select(pc => language == "ar" ? pc.Category.ArName : pc.Category.EnName).ToList()))
            .ForMember(e => e.Rating,
                s => s.MapFrom(e =>
                    Math.Round(
                        e.Product.ProductReviews.Where(r => r.IsApproved).Any()
                            ? e.Product.ProductReviews.Where(r => r.IsApproved).Average(r => r.Rate)
                            : 0, 1)));
    }
}