using AutoMapper;
using Domain.Models.Product;

namespace Application.AutoMapper.Profiles.Product;

public class ProductGalleryMapper : Profile
{
    public ProductGalleryMapper()
    {
        CreateMap<ProductGallery, ProductMediaVM>()
            .ReverseMap();
    }
}