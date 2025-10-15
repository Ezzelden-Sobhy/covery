using Application.ViewModels;
using Application.ViewModels.Users;
using AutoMapper;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.ManageUser;
using Microsoft.AspNetCore.Identity;

namespace Application.AutoMapper.Profiles.User;

public class RoleMapper : Profile
{
    public RoleMapper()
    {
         
            CreateMap<RoleViewModel, ApplicationRole>().ReverseMap();
         
            CreateMap<ApplicationRole, RoleVM>().ReverseMap();
           
    }
}