using Application.AutoMapper.Localization;
using Application.ViewModels;
using Application.ViewModels.Category;
using Application.ViewModels.HomePage;
using Application.ViewModels.Product;
using AutoMapper;
using Data.Service;
using Domain.Models.Product;

namespace Application.AutoMapper.Profiles.Product;

public class ProductMapper : Profile
{
    public ProductMapper()
    {
        string? language = "en";
        string? userId = null;

        CreateMap<ProductSEO, ProductSEOVM>();
        CreateMap<ProductSEOVM, ProductSEO>();

        CreateMap<Domain.Models.Product.Product, ProductVM>();
        CreateMap<ProductVM, ProductVM>();
        CreateMap<Domain.Models.Product.Product, SelectListVM>()
            .ForMember(e => e.Name, s => s.MapFrom(src => LocalizationMappers.MapLocalizedName(src, "en")));


        CreateMap<Domain.Models.Product.Product, ProductDataTable>()
            .ForMember(e => e.BrandName, s => s.MapFrom(s => s.Brand != null ? s.Brand.EnName : null));

        CreateMap<Domain.Models.Product.Product, ProductViewModel>()
            .ForMember(e => e.BrandName, s => s.MapFrom(s => s.Brand != null ? s.Brand.EnName : null))
            .ForMember(e => e.ProductPrice, s => s.MapFrom(s => s.Price != null ? s.Price.ProductPrice : null))
            .ForMember(e => e.LowestCombinePrice,
                s => s.MapFrom(s => s.Price != null ? s.Price.LowestProductAttributesCombinePrice : null))
            .ForMember(e => e.TaxCategoryName, s => s.MapFrom(s => s.TaxCategory != null ? s.TaxCategory.EnName : null))
            .ForMember(e => e.CategoryName,
                s => s.MapFrom(e =>
                    e.ProductCategories != null
                        ? string.Join(" - ", e.ProductCategories.Select(pc => pc.Category.EnName))
                        : null))
            ;


        CreateMap<ProductVM, Domain.Models.Product.Product>()
            .ForMember(e => e.ProductCategories,
                s => s.MapFrom(s =>
                    s.Categories.Select(CategoryId => new ProductCategory
                        { ProductId = s.Id, CategoryId = CategoryId })))
            .ForMember(e => e.ProductTags,
                s => s.MapFrom(s => s.Tags.Select(TagId => new ProductTag { ProductId = s.Id, TagId = TagId })))
            .ReverseMap()
            .ForMember(e => e.Categories,
                s => s.MapFrom(s => s.ProductCategories.Where(ae => ae.ProductId == s.Id).Select(s => s.CategoryId)))
            .ForMember(e => e.Tags,
                s => s.MapFrom(s => s.ProductTags.Where(ae => ae.ProductId == s.Id).Select(s => s.TagId)));


        CreateMap<Domain.Models.Product.Product, SectionProductLightVM>()
            .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)))
            .ForMember(e => e.ProductPrice, s => s.MapFrom(p =>
                p.ProductAttributeCombinations.Any(c => c.Published)
                    ? p.Price.LowestProductAttributesCombinePrice
                    : p.Price.ProductPrice))
            .ForMember(e => e.HasProductAttributesCombine,
                s => s.MapFrom(p => p.ProductAttributeCombinations.Any(c => c.Published)))
            .ForMember(e => e.AvailableInStock, s => s.MapFrom(s => s.WarehouseStock.Where(ws => ws.ProductId == s.Id)
                .Any(ws => (ws.Product.Published && ws.AvailableQuantity > 0) ||
                           (ws.Product.Published && ws.ProductAttributeCombinationId.HasValue))))
            .ForMember(e => e.Picture,
                s => s.MapFrom(s => s.Picture != null ? Config.ImageflowS3Key + s.Picture : null))
            .ForMember(e => e.OldPrice, s => s.MapFrom(s => s.Price.OldPrice))
            .ForMember(e => e.CategoryName,
                s => s.MapFrom(e =>
                    e.ProductCategories.Select(pc => language == "ar" ? pc.Category.ArName : pc.Category.EnName)
                        .ToList()))
            .ForMember(e => e.IsFavorite,
                s => s.MapFrom(e =>
                    e.UserFavorites.Any(s => userId != null && s.ProductId == e.Id && s.UserId == userId)))
            .ForMember(e => e.Rating,
                s => s.MapFrom(e =>
                    Math.Round(
                        e.ProductReviews.Where(r => r.IsApproved).Any()
                            ? e.ProductReviews.Where(r => r.IsApproved).Average(r => r.Rate)
                            : 0, 1)))
            ;


        CreateMap<Domain.Models.Product.Product, ProductDetailsLightVM>()
            .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)))
            .ForMember(e => e.ProductCategories, s => s.Ignore())
            .ForMember(e => e.BrandName,
                s => s.MapFrom(s => s.Brand != null ? LocalizationMappers.MapLocalizedName(s.Brand, language) : null))

    // Short Description with category fallback
    .ForMember(e => e.ShortDescription,
        s => s.MapFrom(e =>
            !string.IsNullOrWhiteSpace(language == "ar" ? e.ArShortDescription : e.EnShortDescription)
                ? (language == "ar" ? e.ArShortDescription : e.EnShortDescription)
                : e.ProductCategories != null && e.ProductCategories.Any() && e.ProductCategories.FirstOrDefault()!.Category != null
                    ? (language == "ar"
                        ? e.ProductCategories.FirstOrDefault()!.Category!.ArDescription
                        : e.ProductCategories.FirstOrDefault()!.Category!.EnDescription
                        )
                    : null))

    // Full Description with category fallback
    .ForMember(e => e.FullDescription,
        s => s.MapFrom(e =>
            !string.IsNullOrWhiteSpace(language == "ar" ? e.ArFullDescription : e.EnFullDescription)
                ? (language == "ar" ? e.ArFullDescription : e.EnFullDescription)
                : e.ProductCategories != null && e.ProductCategories.Any() && e.ProductCategories.FirstOrDefault()!.Category != null
                    ? (language == "ar"
                        ? e.ProductCategories.FirstOrDefault()!.Category!.ArDescription
                        : e.ProductCategories.FirstOrDefault()!.Category!.EnDescription
                        )
                    : null))

    // Meta Title with category fallback
    .ForMember(e => e.MetaTitle,
        s => s.MapFrom(e =>
            e.ProductSEO != null && !string.IsNullOrWhiteSpace(language == "ar" ? e.ProductSEO.ArMetaTitle : e.ProductSEO.EnMetaTitle)
                ? (language == "ar" ? e.ProductSEO.ArMetaTitle : e.ProductSEO.EnMetaTitle)
                : e.ProductCategories != null && e.ProductCategories.Any() && e.ProductCategories.FirstOrDefault()!.Category != null
                    ? (language == "ar"
                        ? e.ProductCategories.FirstOrDefault()!.Category!.ArMetaTitle
                        : e.ProductCategories.FirstOrDefault()!.Category!.EnMetaTitle
                        )
                    : null))

    // Meta Description with category fallback
    .ForMember(e => e.MetaDescription,
        s => s.MapFrom(e =>
            e.ProductSEO != null && !string.IsNullOrWhiteSpace(language == "ar" ? e.ProductSEO.ArMetaDescription : e.ProductSEO.EnMetaDescription)
                ? (language == "ar" ? e.ProductSEO.ArMetaDescription : e.ProductSEO.EnMetaDescription)
                : e.ProductCategories != null && e.ProductCategories.Any() && e.ProductCategories.FirstOrDefault()!.Category != null
                    ? (language == "ar"
                        ? e.ProductCategories.FirstOrDefault()!.Category!.ArMetaDescription
                        : e.ProductCategories.FirstOrDefault()!.Category!.EnMetaDescription)
                    : null))

    // Meta Keywords with category fallback
    .ForMember(e => e.MetaKeywords,
        s => s.MapFrom(e =>
            e.ProductSEO != null && !string.IsNullOrWhiteSpace(language == "ar" ? e.ProductSEO.ArMetaKeywords : e.ProductSEO.EnMetaKeywords)
                ? (language == "ar" ? e.ProductSEO.ArMetaKeywords : e.ProductSEO.EnMetaKeywords)
                : e.ProductCategories != null && e.ProductCategories.Any() && e.ProductCategories.FirstOrDefault()!.Category != null
                    ? (language == "ar"
                        ? e.ProductCategories.FirstOrDefault()!.Category!.ArMetaKeywords
                        : e.ProductCategories.FirstOrDefault()!.Category!.EnMetaKeywords)
                    : null))


            .ForMember(e => e.ProductPrice, s => s.MapFrom(s => s.Price.ProductPrice))
            .ForMember(e => e.Picture, s => s.MapFrom(s => s.Picture))

            .ForMember(e => e.CategoryName,
                s => s.MapFrom(e =>
                    e.ProductCategories.Select(pc => language == "ar" ? pc.Category.ArName : pc.Category.EnName)
                        .ToList()))
            .ForMember(e => e.catIds, s => s.MapFrom(s => s.ProductCategories.Select(pc => pc.Category.Id).ToList()))
            .ForMember(e => e.ProductGalleries,
                s => s.MapFrom(s => s.ProductGalleries.Where(e => !e.Hidden).OrderBy(e => e.DisplayOrder)))
            .ForMember(e => e.ProductTips,
                s => s.MapFrom(s => s.ProductTips.Where(e => !e.Hidden).OrderBy(e => e.DisplayOrder)))
            .ForMember(e => e.RelatedProduct,
                s => s.MapFrom(s =>
                    s.ParentProduct
                        .Where(e => e.RelatedProduct.Published && !e.RelatedProduct.Hidden && !e.RelatedProduct.Deleted)
                        .OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id).Take(15)))
            .ForMember(e => e.ProductReviewTips,
                s => s.MapFrom(s => s.ProductReviewTips.Where(e => !e.Hidden).OrderBy(e => e.DisplayOrder)))
            .ForMember(e => e.ProductReviews,
                s => s.MapFrom(s => s.ProductReviews.Where(e => e.IsApproved).OrderByDescending(e => e.CreatedOnUtc)))
            .ForMember(e => e.Rate,
                s => s.MapFrom(e =>
                    Math.Round(
                        e.ProductReviews.Where(r => r.IsApproved).Any()
                            ? e.ProductReviews.Where(r => r.IsApproved).Average(r => r.Rate)
                            : 0, 1)))
            ;
        
        
        CreateMap<Domain.Models.Product.Product, KeyValue>()
            .ForMember(e => e.Name, s => s.MapFrom(src => src.EnName))
            .ForMember(e => e.Id, s => s.MapFrom(src => src.Id))
            .ForMember(e => e.Image, s => s.MapFrom(src => Config.ImageflowS3Key + src.Picture));

    }
}