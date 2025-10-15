using Application.Service.Helpers;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.Service.Interface.Cache;
using Application.ViewModels;
using Application.ViewModels.HomePage;
using AutoMapper;
using Data.Service;
using Data.UnitOfWork;
using Domain.Models.Banner;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Service.Implementation
{
    public class HomeBannerService : ServiceBase<Banner>, IHomeBannerService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly ICacheService _cache;

        public HomeBannerService(IMapper mapper, UnitOfWork uoW, ICacheService cache)
        {
            _mapper = mapper;
            _UoW = uoW;
            _cache = cache;
        }

        public async Task<BannerVM> GetFirstBanner()
        {
            return await _UoW.BannerRepository.GetFirstProjectionAsync<BannerVM>(config: _mapper.ConfigurationProvider);
        }

        public async Task<BannerLightVM?> GetFirstLightBanner(string language)
        {
            return await _UoW.BannerRepository.GetFirstProjectionAsync<BannerLightVM>(
                config: _mapper.ConfigurationProvider, ProjectionParameters: new { language },
                predicate: e => !e.Hidden);
        }

        public async Task<bool> AddAsync(BannerVM homeBannerVM)
        {
            try
            {
                var homeBanner = _mapper.Map<Banner>(homeBannerVM);

                await _UoW.BannerRepository.AddAsync(homeBanner);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.CreationSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {
            }

            PushLog(Message(CommandResultType.CreationFailed));

            return false;
        }

        public async Task<bool> UpdateAsync(BannerVM homeBannerVM)
        {
            try
            {
                var homeBanner = _mapper.Map<Banner>(homeBannerVM);
                _UoW.BannerRepository.Update(homeBanner);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {
            }

            PushLog(Message(CommandResultType.UpdateFailed));

            return false;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var city = await _UoW.BannerRepository.GetByIdAsync(id);
                if (city != null)
                {
                    city.Deleted = true;
                    _UoW.BannerRepository.Update(city);

                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        PushLog(Message(CommandResultType.UpdateSuccess));
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
            }

            PushLog(Message(CommandResultType.DeleteFailed));

            return false;
        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _UoW.BannerRepository.Any(e => e.Id == id && !e.Hidden && !e.Deleted);
        }


        public async Task<BannerVM?> GetAsync(int id)
        {
            return await _UoW.BannerRepository.GetFirstProjectionAsync<BannerVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && !e.Deleted);
        }


        public async Task<IEnumerable<BannerVM>> GetAllAsync()
        {
            return await _UoW.BannerRepository.GetProjectionAsync<BannerVM>(config: _mapper.ConfigurationProvider,
                language: "en",
                predicate: e => !e.Deleted);
        }


        public async Task<IEnumerable<BannerLightVM>?> GetAllVMAsync(string language)
        {
            var key = $"banners_{language}";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<IEnumerable<BannerLightVM>>(key);

            // otherwise load from DB...
            var data = await _UoW.BannerRepository.GetProjectionAsync<BannerLightVM>(
                config: _mapper.ConfigurationProvider,
                language: language,
                predicate: e => !e.Deleted && !e.Hidden,
                orderBy: e => e.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id)
            );

            // then cache it for 0 minutes
            await _cache.SetAsync(key, data, Config.AbsoluteExpirationMinute);
            return data;
        }
    }
}