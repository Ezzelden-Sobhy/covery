using Application.Service.Interface.Base;
using Application.ViewModels.Category;
using Application.ViewModels.Invoices;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace Application.Service.Interface
{
    public interface ITaxCategoryService : IService
    {

        #region Dashboard
        public Task<IEnumerable<TaxCategoryVM>?> GetAllAsync();
        public Task<SelectList> GetTaxCategorySelectListAsync(int? selectedId = null);    
        public Task<TaxCategoryVM?> GetAsync(int id);
        public Task<bool> AddAsync(TaxCategoryVM model);
        public Task<bool> UpdateAsync(TaxCategoryVM model);
        public Task<bool> DeleteAsync(int id);
        public Task<bool> AnyAsync(int id);

        #endregion




    }
}
