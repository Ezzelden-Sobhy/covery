using System.Globalization;
using Application.ViewModels.Product;
using AutoMapper;
using Data.Service;
using Domain.Models;
using Domain.Models.Product;

namespace Application.AutoMapper.Profiles.Product;

public class ProductReviewMapper : Profile
{
    public ProductReviewMapper()
    {
        string? language = "en";
        CreateMap<ProductReviewTip, ProductReviewTipLightVM>()
            .ForMember(e => e.Name, s => s.MapFrom(e => language == "ar" ? e.ArName : e.EnName))
            .ForMember(e => e.Description, s => s.MapFrom(e => language == "ar" ? e.ArDescription : e.EnDescription))
            .ForMember(e => e.Picture, s => s.MapFrom(s => Config.PictureBaseURL + s.Picture))

            ;

        CreateMap<ProductReview, ProductReviewLightVM>()
            .ForMember(e => e.FullName, s => s.MapFrom(s => s.User.UserInfo.FullName))
            .ForMember(e => e.Picture, s => s.MapFrom(s =>   s.User != null && s.User.UserInfo != null && s.User.UserInfo.Picture != null   ? Config.ImageflowS3Key + s.User.UserInfo.Picture   : null))
            .ForMember(e => e.CreatedOnUtc, s => s.MapFrom(s => s.CreatedOnUtc != null  ? s.CreatedOnUtc.ToString("dd MMM yyyy", new CultureInfo(language == "ar" ? "ar-EG" : "en-GB"))  : null));

        
        
        CreateMap<ProductReview, ProductReviewDataTable>()
            .ForMember(e => e.ProductName, s => s.MapFrom(s => s.Product != null ? s.Product.EnName : null))
            .ForMember(e => e.Email, s => s.MapFrom(s => s.User != null ? s.User.Email : null))
            .ForMember(e => e.BrandName,
                s => s.MapFrom(s => s.Product.Brand != null ? s.Product.Brand.EnName : null));


        CreateMap<ProductReview, ProductReviewVM>().ReverseMap();
        
        CreateMap<ReviewTip, ReviewTipVM>().ReverseMap();
        CreateMap<ProductReviewTip, ProductReviewTipVM>().ReverseMap();

    }
}