using Application.ViewModels.City;
using AutoMapper;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.AutoMapper.Profiles.City;

public class CityMapper : Profile
{
    public CityMapper()
    {
        string? language = "en";
        CreateMap<Domain.Models.City.City, CityVM>()
            .ForMember(e => e.State, s => s.MapFrom(s => s.State != null ? s.State.EnName : null))
            .ReverseMap();

        CreateMap<Domain.Models.City.City, CityLightVM>()
            .ForMember(e => e.Id, s => s.MapFrom(s => s.Id))
            .ForMember(e => e.Name, s => s.MapFrom(s => language == "ar" ? s.ArName : s.EnName))
            ;


        CreateMap<Domain.Models.City.City, SelectListItem>()
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Text, opt => opt.MapFrom(src => src.EnName));
    }
}