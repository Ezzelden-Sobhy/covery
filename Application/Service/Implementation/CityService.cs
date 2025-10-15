using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.Service.Interface.Cache;
using Application.ViewModels;
using Application.ViewModels.City;
using Application.ViewModels.Users;
using AutoMapper;
using Data.Service;
using Data.UnitOfWork;
using Domain.Models.City;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class CityService : ServiceBase<City>, ICityService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly ICacheService _cache;
        public CityService(IMapper mapper, UnitOfWork uoW, ICacheService cache)
        {
            _mapper = mapper;
            _UoW = uoW;
            _cache = cache;
        }

        #region Dashboard

        public async Task<IEnumerable<CityVM>> GetAllAsync()
        {
            return await _UoW.CityRepository.GetProjectionAsync<CityVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => !e.Deleted);
        }
        public async Task<bool> AddAsync(CityVM cityVM)
        {
            try
            {
                var city = _mapper.Map<City>(cityVM);

                await _UoW.CityRepository.AddAsync(city);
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
        public async Task<bool> UpdateAsync(CityVM cityVM)
        {

            try
            {
                var city = _mapper.Map<City>(cityVM);
                _UoW.CityRepository.Update(city);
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
                var city = await _UoW.CityRepository.GetByIdAsync(id);
                if (city != null)
                {

                    city.Deleted = true;
                    _UoW.CityRepository.Update(city);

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
            return await _UoW.CityRepository.Any(e => e.Id == id && e.Hidden != true);
        }
        public async Task<IEnumerable<CityLightVM>?> GetCityVmAsync( int? statedId = null  ,string? language = null)
        {
            var key = $"get_cities_{statedId ?? 0}_{language}";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<IEnumerable<CityLightVM>>(key);

            // otherwise load from DB...
            var cities =await _UoW.CityRepository.GetProjectionAsync<CityLightVM>(config: _mapper.ConfigurationProvider, language: language,
                predicate: e => !e.Deleted && !e.Hidden  && (statedId == null || statedId == e.StateId));
            
            // then cache it for 0 minutes
            await _cache.SetAsync(key, cities ?? new List<CityLightVM>(), Config.AbsoluteExpirationMinute);
            return cities;
        }
        public async Task<SelectList> GetCitySelectListAsync(  int statedId , int? cityId = null , string? language = null)
        {
            var getCities = await GetCityVmAsync(statedId, language:language);
            return new SelectList(getCities, "Id", "Name", cityId);
        }

        public async Task<CityVM?> GetAsync(int id)
        {
            return await _UoW.CityRepository.GetFirstProjectionAsync<CityVM>(config: _mapper.ConfigurationProvider, predicate: e => e.Id == id);
        }

        #endregion




    }
}
