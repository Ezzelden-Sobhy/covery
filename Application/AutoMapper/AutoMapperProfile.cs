using Application.ViewModels.Error;
using AutoMapper;
using Domain.Models;
using Domain.Models.Error;

namespace Application.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            #region Other

            CreateMap<SMSProvider, Configuration>()
                .ReverseMap();

            CreateMap<Error, ErrorVM>()
                .ReverseMap();

         
            #endregion
        }

       
    }
}