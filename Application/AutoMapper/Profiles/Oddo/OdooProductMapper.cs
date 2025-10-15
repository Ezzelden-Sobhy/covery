using AutoMapper;
using Domain.Models.OdooVM;

namespace Application.AutoMapper.Profiles.Oddo;

public class OdooProductMapper : Profile
{
    public OdooProductMapper()
    {
        CreateMap<OdooProduct, OdooProductDTVM>();
        CreateMap<OdooProductVariant, OdooProductVariantDTVM>();
        CreateMap<OdooProductVariantLine, OdooProductVariantLineDTVM>()
            .ForMember(e => e.ValueName, s => s.MapFrom(s => (s.ValueName)))
            .ForMember(e => e.ValueIds, s => s.MapFrom(s => (s.ValueIds)))
            ;
        CreateMap<OdooProduct, OdooProductVM>().ReverseMap();
        CreateMap<OdooProductVariant, OdooProductVariantVM>().ReverseMap();
        CreateMap<OdooProductVariantLine, OdooProductVariantLineVM>().ReverseMap();

    }
}