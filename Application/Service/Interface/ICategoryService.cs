using Application.Service.Interface.Base;
using Application.ViewModels.Category;
using Application.ViewModels.Enums;
using Application.ViewModels.HomePage;
using Application.ViewModels.Invoices;
using Application.ViewModels.Warehouse;
using Domain.Models.Category;
using Domain.Models.OdooVM;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace Application.Service.Interface
{
    public interface ICategoryService : IService
    {

        #region Dashboard
        public Task<IEnumerable<CategoryDatatableVM>?> GetAllAsync();
        public  Task<IEnumerable<CategoryVM>?> GetAllParentCategoryAsync(int? id = null);
        public Task<SelectList> GetCategorySelectListAsync(int? selectedId = null);    
        public Task<CategoryVM?> GetAsync(int id);
        public Task<bool> AddAsync(CategoryVM Category);
        public Task<bool> UpdateAsync(CategoryVM Category);
        public Task<bool> DeleteAsync(int id);
        public Task<bool> AnyAsync(int id);
        public Task<MultiSelectList> GetCategoryMultiSelectList(IEnumerable<int>? Selected = null);
        public Task<MultiSelectList> GetMultiSCategoriesForSection(int sectionId, IEnumerable<int>? selected = null);

        #endregion

        Task<HashSet<int>?> GetCategoryIds();
        Task<List<CategoryFilterVM>?> GetSubcategories(int parentCategoryId);
        HashSet<int> GetDistinctIds(IList<CategoryFilterVM> categories);
        Task<bool> UpdateCategoryFilterData(string data , int id);
        public Task<IEnumerable<WarehouseCategoryVM>> GetWareHouseCategoryAsync();


        #region Web

        public Task<IEnumerable<SelectListVM>?> GetTopCategoryAsync(string language, TopCategory category);
        public IQueryable<SectionCategoryLightVM>? GetAllWebAsync(string language, List<int> catIds);
        public Task<IEnumerable<Category>?> GetCategorySidebarAsync(string? language = null);
        public Task<IEnumerable<CategoryLightVM>?> GetCategoryNavbarAsync(string? language = null);

        #endregion


        #region Odoo

        public Task<OdooCategory?> GetByIdAsync(int id);

        #endregion

    }
}
