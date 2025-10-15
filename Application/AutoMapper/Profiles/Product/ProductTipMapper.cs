using Application.ViewModels.Product;
using AutoMapper;
using Data.Service;
using Domain.Models;
using Domain.Models.Product;

namespace Application.AutoMapper.Profiles.Product;

public class ProductTipMapper : Profile
{
    public ProductTipMapper()
    {
        string? language = "en";
        CreateMap<ProductTip, ProductTipLightVM>()
            .ForMember(e => e.Name, s => s.MapFrom(e => language == "ar" ? e.ArName : e.EnName))
            .ForMember(e => e.Description, s => s.MapFrom(e => language == "ar" ? e.ArDescription : e.EnDescription))
            .ForMember(e => e.Picture, s => s.MapFrom(s => Config.PictureBaseURL + s.Picture))
            ;
        
        CreateMap<ProductTip, ProductTipVM>().ReverseMap();


    }
}