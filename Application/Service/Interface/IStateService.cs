using Application.Service.Interface.Base;
using Application.ViewModels;
using Application.ViewModels.City;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Service.Interface
{
    public interface IStateService : IService
    {

        #region Dashboard

        public Task<IEnumerable<StateVM>> GetAllAsync();

        public Task<IEnumerable<StateLightVM>?> GetVmAsync(string? language = null);

        public Task<SelectList> GetSelectListAsync(string? language = null, int? selectedId = null);

        public Task<bool> AddAsync(StateVM model);

        public Task<bool> UpdateAsync(StateVM model);

        public Task<bool> DeleteAsync(int id);

        public Task<bool> AnyAsync(int id);
        public Task<StateVM?> GetAsync(int id);

        #endregion
    }
}
