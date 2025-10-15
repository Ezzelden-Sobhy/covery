using Application.ViewModels;
using Application.ViewModels.Coupon;
using AutoMapper;
using Domain.Models.Coupon;

namespace Application.AutoMapper.Profiles.CouponCode;

public class CouponMapper : Profile
{
    public CouponMapper()
    {
        CreateMap<Domain.Models.Coupon.CouponCode, CouponCodeVM>().ReverseMap();


        CreateMap<CouponCategoryVM, CouponCodeWithCategory>();
        CreateMap<CouponCodeWithCategory, CouponCategoryVM>()
            .ForMember(e => e.CategoryName, s => s.MapFrom(s => s.Category != null ? s.Category.EnName : null));

    }
}