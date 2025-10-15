using AutoMapper;
using Domain.Models.OdooVM.Transaction;

namespace Application.AutoMapper.Profiles.Oddo;

public class OdooTransactionMapper : Profile
{
    public OdooTransactionMapper()
    {
        CreateMap<OdooTransaction, OdooTransactionViewModel>()
            .ForMember(e => e.FullName,
                s => s.MapFrom(s => s.User != null && s.User.UserInfo != null ? s.User.UserInfo.Gender : null))
            .ForMember(e => e.Email, s => s.MapFrom(s => s.User != null ? s.User.Email : null))
            .ReverseMap();

    }
}