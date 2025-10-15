using Application.ViewModels.Product;
using AutoMapper;
using Domain.Models.Product;

namespace Application.AutoMapper.Profiles.Product;

public class PriceMapper : Profile
{
    public PriceMapper()
    {
        CreateMap<Price, PriceVM>();
        CreateMap<PriceVM, Price>();

    }
}