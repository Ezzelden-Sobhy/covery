using AutoMapper;
using Domain.Models.OdooVM;
using Domain.Models.OdooVM.ShippingMethods;

namespace Application.AutoMapper.Profiles.Oddo;

public class OdooShippingMethodMapper : Profile
{
    public OdooShippingMethodMapper()
    {
        CreateMap<OdooShippingMethod, OdooShippingMethodDTVM>();


        CreateMap<OdooShippingMethodVM, OdooShippingMethod>();
        CreateMap<OdooShippingMethodVM, Domain.Models.City.City>()
            .ForMember(e => e.ArName, s => s.MapFrom(s => s.ArName ?? s.Name))
            .ForMember(e => e.EnName, s => s.MapFrom(s => s.Name ))
            .ForMember(e => e.DeliveryCharge, s => s.MapFrom(s => s.FixedPrice ))
            .ForMember(e => e.OdooShippingId, s => s.MapFrom(s => s.OdooShippingId ))
            ;
    }
}