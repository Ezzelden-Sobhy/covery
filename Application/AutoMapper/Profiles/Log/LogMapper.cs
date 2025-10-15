using AutoMapper;
using Domain.Models;

namespace Application.AutoMapper.Profiles.Log;

public class LogMapper : Profile
{
    public LogMapper()
    {
        
        CreateMap<Domain.Models.Log, LogViewModel>()
            .ForMember(e => e.FullName,
                s => s.MapFrom(s => s.User != null && s.User.UserInfo != null ? s.User.UserInfo.Gender : null))
            .ForMember(e => e.Email, s => s.MapFrom(s => s.User != null ? s.User.Email : null))
            .ReverseMap();

        
       
    }
}