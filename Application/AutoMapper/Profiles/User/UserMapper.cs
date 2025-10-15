using Application.ViewModels;
using Application.ViewModels.Users;
using AutoMapper;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.ManageUser;
using Microsoft.AspNetCore.Identity;

namespace Application.AutoMapper.Profiles.User;

public class UserMapper : Profile
{
    public UserMapper()
    {
           CreateMap<ApplicationUser, UpdateDashboardVM>();
            CreateMap<UpdateDashboardVM, ApplicationUser>();


            CreateMap<UserInfo, UserInfoVM>();

            CreateMap<UserInfoVM, UserInfo>()
                //.ForMember(e => e.FullName,
                //    s =>
                //        s.MapFrom(s => s.GetFullName()))
                ;

            CreateMap<RegisterDashboardVM, ApplicationUser>();


            CreateMap<RoleViewModel, ApplicationRole>().ReverseMap();
            CreateMap<ApplicationUser, UserEditViewModel>()
                .ForMember(e => e.Gender, s => s.MapFrom(s => s.UserInfo.Gender))
                //.ForMember(e => e.Picture, s => s.MapFrom(s => (s.Picture != null ? Config.PictureBaseURL + s.Picture : null)))
                .ForMember(e => e.MobilePicture,
                    s => s.MapFrom(s => (s.UserInfo.Picture != null ? s.UserInfo.Picture : null)))
                .ReverseMap();

            CreateMap<ApplicationRole, RoleVM>().ReverseMap();

            CreateMap<ApplicationUser, UserEditInfoViewModel>();
            CreateMap<IdentityResult, IdentityResultViewModel>()
                .ReverseMap();
            CreateMap<ApplicationUser, UserDetailsVM>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.UserInfo.FullName))
                .ForMember(dest => dest.Picture, opt => opt.MapFrom(src => src.UserInfo.Picture))
                .ForMember(dest => dest.Mobile, opt => opt.MapFrom(src => src.UserInfo.Mobile))
                .ForMember(dest => dest.Roles,
                    opt => opt.MapFrom(src => string.Join(" / ", src.UserRoles.Select(c => c.Role.Name))))
                .ForMember(dest => dest.IsSales,
                    opt => opt.MapFrom(src => src.UserRoles.Any(c => c.Role.Name == nameof(Roles.Sales))))
                ;

            CreateMap<ApplicationUser, UserEditInfoViewModel>();
            CreateMap<ApplicationUser, UserTableViewModel>()
                .ForMember(e => e.FullName, s => s.MapFrom(s => s.UserInfo != null ? s.UserInfo.FullName : null))
                .ForMember(e => e.Nationality,
                    s => s.MapFrom(s => s.UserInfo.Nationality != null ? s.UserInfo.Nationality.EnName : null))
                .ForMember(e => e.Mobile, s => s.MapFrom(s => s.UserInfo != null ? s.UserInfo.Mobile : null))
                .ForMember(e => e.Email, s => s.MapFrom(s => s.Email))
                .ForMember(e => e.Gender,
                    s => s.MapFrom(s => s.UserInfo.Gender != null ? s.UserInfo.Gender.DisplayName() : null))
                .ForMember(e => e.Picture,
                    s => s.MapFrom(s => (s.UserInfo.Picture != null ? s.UserInfo.Picture : null)))
                .ForMember(e => e.BirthDay,
                    s => s.MapFrom(s => s.UserInfo.BirthDay != null ? s.UserInfo.BirthDay : null))
                .ForMember(e => e.Roles,
                    s => s.MapFrom(s => s.UserRoles != null ? s.UserRoles.Select(d => d.Role.Name) : null));


            CreateMap<ApplicationUser, DashboardEditViewModel>()
                .ReverseMap();

            CreateMap<UserEditInfoViewModel, UserEditApi>()
                .ReverseMap();

            CreateMap<UserEditInfoViewModel, UserEditViewModel>()
                .ReverseMap();

            CreateMap<IdentityResult, IdentityResultViewModel>().ReverseMap();
            CreateMap<IdentityError, ErrorRequestViewModel>().ReverseMap();
            
            
            CreateMap<BankInfo, BankInfoVM>()
                .ReverseMap();

            CreateMap<MediaInfo, MediaInfoVM>()
                .ReverseMap();

            CreateMap<OtherInfo, OtherInfoVM>()
                .ReverseMap();
    }
}