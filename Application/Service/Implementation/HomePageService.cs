using Amazon.Runtime.Internal.Util;
using Application.Filter.Base;
using Application.Service.Helpers;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.HomePage;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Implementation
{
    public class HomePageService  : ServiceBase<HomePageDto> , IHomePageService
    {
        private IHomeBannerService _bannerService;
        private ISectionService  _sectionService;
        private readonly IMemoryCache _cache;

        public HomePageService(IHomeBannerService bannerService, ISectionService sectionService, IMemoryCache cache)
        {
            _bannerService = bannerService;
            _sectionService = sectionService;
            _cache = cache;
        }

        public async Task<HomePageDto> GetHomePageAsync(string language, string? userId = null)
        {
            var banners = await _bannerService.GetAllVMAsync(language);
            var sections = await _sectionService.GetAllLightAsync(language, userId);

            return new HomePageDto
            {
                HomeBanners = banners,
                Sections = sections,
            };
        }

    }
}
