using Application.ViewModels.LoginsHistory;
using AutoMapper;
using Domain.Models;
using Domain.Models.LoginsHistory;

namespace Application.AutoMapper.Profiles.User;

public class LoginHistoryMapper : Profile
{
    public LoginHistoryMapper()
    {
        CreateMap<LoginHistoryVM, LoginHistory>()
            .ForMember(dest => dest.CreatedOnUtc, opt => opt.MapFrom(src => Extantion.AddUtcTime()))
            ;

        CreateMap<LoginHistory, LoginHistoryDatatable>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.User.UserInfo.FullName))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email));

    }
}