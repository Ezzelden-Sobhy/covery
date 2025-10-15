using Application.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.AutoMapper.Profiles.State;

public class StateMapper : Profile
{
    public StateMapper()
    {
        string? language = "en";
        CreateMap<Domain.Models.State, StateVM>().ReverseMap();

        CreateMap<Domain.Models.State, StateLightVM>()
            .ForMember(e => e.Id, s => s.MapFrom(s => s.Id))
            .ForMember(e => e.Name, s => s.MapFrom(s => language == "ar" ? s.ArName : s.EnName))
            ;


        CreateMap<Domain.Models.State, SelectListItem>()
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Text, opt => opt.MapFrom(src => src.EnName));

    }
}