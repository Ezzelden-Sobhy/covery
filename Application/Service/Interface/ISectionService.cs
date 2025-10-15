using Application.Service.Interface.Base;
using Application.ViewModels;
using Application.ViewModels.Category;
using Application.ViewModels.HomePage;
using Application.ViewModels.Invoices;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace Application.Service.Interface
{
    public interface ISectionService : IService
    {

        #region Dashboard
        public Task<IEnumerable<SectionVM>> GetAllAsync();
        
        public Task<SectionVM?> GetAsync(int id);

        public Task<bool> AddAsync(Domain.Models.Sections.Section model);
        
        public Task<bool> UpdateAsync(SectionVM model);
        public Task<bool> UpdateSectionFilterData(string data, int id);
        
        public Task<bool> DeleteAsync(int id);
        
        public Task<bool> AnyAsync(int id);

        #endregion


        #region Web

        public Task<IEnumerable<SectionLightVM>?> GetAllLightAsync(string language, string? UserId = null);
        public Task<bool> IncrementClickCount(int id);


        #endregion

    }
}
