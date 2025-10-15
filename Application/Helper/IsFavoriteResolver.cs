using Application.ViewModels.HomePage;
using AutoMapper;
using Domain.Models.Sections;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Application.Helper
{
    public class IsFavoriteResolver : IValueResolver<SectionProduct, SectionProductLightVM, bool>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IsFavoriteResolver(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public bool Resolve(SectionProduct source, SectionProductLightVM destination, bool destMember, ResolutionContext context)
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return false; 
            }

            return source.Product.UserFavorites.Any(fav => fav.UserId == userId && fav.Product.Id == source.Product.Id);
        }
    }

}
