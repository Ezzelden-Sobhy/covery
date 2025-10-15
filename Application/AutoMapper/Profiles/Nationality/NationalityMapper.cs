using Application.AutoMapper.Localization;
using Application.ViewModels;
using Application.ViewModels.Category;
using AutoMapper;

namespace Application.AutoMapper.Profiles.Nationality;

public class NationalityMapper : Profile
{
    public NationalityMapper()
    {
        string? language = "en";
        CreateMap<Domain.Models.Nationality, NationalityVM>().ReverseMap();

        CreateMap<Domain.Models.Nationality, NationalityLightVM>()
            .ForMember(e => e.Id, s => s.MapFrom(s => s.Id))
            .ForMember(e => e.Name, s => s.MapFrom(s => s.EnName));

        CreateMap<Domain.Models.Nationality, SelectListVM>().ForMember(e => e.Name,
            s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)));

    }
}