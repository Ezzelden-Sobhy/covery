using Application.ViewModels.Feedbacks;
using AutoMapper;
using Domain.Models;

namespace Application.AutoMapper.Profiles.Feedback;

public class FeedbackMapper : Profile
{
    public FeedbackMapper()
    {
        CreateMap<FeedbackDTO, Domain.Models.Feedback>()
            ;


        CreateMap<Domain.Models.Feedback, FeedbackDataTable>()
            ;
    }
}