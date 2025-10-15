using Application.ViewModels.Product;
using AutoMapper;

namespace Application.AutoMapper.Profiles.Tip;

public class TipMapper: Profile
{
    public TipMapper()
    {
        CreateMap<Domain.Models.Tip, TipVM>().ReverseMap();

    }
}