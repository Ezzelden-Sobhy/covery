using Application.Service.Interface.Base;
using Application.ViewModels.City;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Service.Interface
{
    public interface ICityService : IService
    {

        #region Dashboard

        public Task<IEnumerable<CityVM>> GetAllAsync();

        Task<IEnumerable<CityLightVM>?> GetCityVmAsync(int? statedId = null , string? language = null);

        public Task<SelectList> GetCitySelectListAsync( int statedId , int? cityId = null , string? language = null);   

        public Task<bool> AddAsync(CityVM city);

        public Task<bool> UpdateAsync(CityVM city);

        public Task<bool> DeleteAsync(int id);

        public Task<bool> AnyAsync(int id);
        public Task<CityVM?> GetAsync(int id);

        #endregion
    }
}
