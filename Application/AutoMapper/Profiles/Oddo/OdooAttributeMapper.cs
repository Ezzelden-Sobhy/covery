using AutoMapper;
using Domain.Models;
using Domain.Models.OdooVM;

namespace Application.AutoMapper.Profiles.Oddo;

public class OdooAttributesMapper : Profile
{
    public OdooAttributesMapper()
    {
        CreateMap<OdooProductAttribute, OdooProductAttributeDTVM>();
        CreateMap<OdooProductAttributeValue, OdooProductAttributeValueDTVM>();
        CreateMap<ApplicationUser, OdooUser>()
            .ForMember(e => e.CustomerId, s => s.MapFrom(s => (s.OdooCustomerId != null ? s.OdooCustomerId : null)))
            .ForMember(e => e.Name, s => s.MapFrom(s => s.UserInfo.FullName))
            .ForMember(e => e.CoveryId, s => s.MapFrom(s => s.Id))
            .ForMember(e => e.Mobile, s => s.MapFrom(s => s.UserInfo.Mobile))
            .ForMember(e => e.OperationType,
                s => s.MapFrom(s =>
                    (s.OdooCustomerId != null && s.OdooCustomerId != 0
                        ? OperationType.EditUser
                        : OperationType.AddUser)))
            ;

    }
}