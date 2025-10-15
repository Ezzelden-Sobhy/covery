using Application.ViewModels.Users;
using AutoMapper;
using Domain.Models;

namespace Application.AutoMapper.Profiles.User;

public class UserAddressMapper : Profile
{
   public UserAddressMapper()
   {
      CreateMap<UserAddress, UserAddressVM>()
         .ForMember(e => e.CityName, s => s.MapFrom(s => s.City != null ? s.City.EnName : null))
         .ForMember(e => e.StateName, s => s.MapFrom(s => s.City != null ? s.State.EnName : null));

      CreateMap<UserAddressVM, UserAddress>();
      CreateMap<UserAddress, UserAddressDataTable>()
         .ForMember(e => e.CityName, s => s.MapFrom(s => s.City != null ? s.City.EnName : null))
         .ForMember(e => e.StateName, s => s.MapFrom(s => s.City != null ? s.State.EnName : null));
   }

}