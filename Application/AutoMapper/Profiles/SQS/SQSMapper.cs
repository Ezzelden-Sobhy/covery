using AutoMapper;
using Domain.Models;

namespace Application.AutoMapper.Profiles.SQS;

public class SQSMapper : Profile
{
    public SQSMapper()
    {
        CreateMap<SQSNotification, SQSNotificationsTableVM>()
            .ForMember(e => e.Status, s => s.MapFrom(s => s.Status.ToString()))
            .ForMember(e => e.OperationType, s => s.MapFrom(s => s.OperationType.ToString()))
            ;

    }
}