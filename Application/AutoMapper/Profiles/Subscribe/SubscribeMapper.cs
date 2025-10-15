using Application.ViewModels;
using AutoMapper;
using Domain.Models;

namespace Application.AutoMapper.Profiles.Subscribe;

public class SubscribeMapper : Profile
{
    public SubscribeMapper()
    {
        CreateMap<Subscriber, SubscriberVM>().ReverseMap();
    }
}