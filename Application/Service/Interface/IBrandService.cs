using Application.Service.Interface.Base;
using Application.ViewModels;
using Application.ViewModels.Category;
using Application.ViewModels.Invoices;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace Application.Service.Interface
{
    public interface IBrandService : IService
    {

        #region Dashboard
        public Task<IEnumerable<BrandVM>> GetAllAsync();
        
        public Task<BrandVM?> GetAsync(int id);

        public Task<bool> AddAsync(BrandVM model);
        
        public Task<bool> UpdateAsync(BrandVM model);
        
        public Task<bool> DeleteAsync(int id);
        
        public Task<bool> AnyAsync(int id);

        public Task<SelectList> GetSelectListAsync(int? selectedId = null);

        #endregion





    }
}
