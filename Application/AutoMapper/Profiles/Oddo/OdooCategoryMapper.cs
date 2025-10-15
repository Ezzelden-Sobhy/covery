using AutoMapper;
using Domain.Models.OdooVM;

namespace Application.AutoMapper.Profiles.Oddo;

public class OdooCategoryMapper : Profile
{
    public OdooCategoryMapper()
    {
        CreateMap<OdooCategory, OdooCategoryDTVM>()
            .ForMember(e => e.ParentCategoryName, s =>
                s.MapFrom(s => s.ParentOdooCategory != null ? s.ParentOdooCategory.Name : null)
            )
            .ForMember(e => e.ParentOdooCategoryId, s =>
                s.MapFrom(s => s.ParentOdooCategory != null ? s.ParentOdooCategory.OdooCategoryId : null)
            )
            ;
        CreateMap<OdooCategory, OdooCategoryVM>().ReverseMap();
    }
}