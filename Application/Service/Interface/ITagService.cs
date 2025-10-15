using Application.Service.Interface.Base;
using Application.ViewModels.Category;
using Application.ViewModels.Tag;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface ITagService : IService
    {

        #region Dashboard

        public Task<bool> AddAsync(TagVM model);
        public Task<bool> AnyAsync(int id);
        public Task<bool> DeleteAsync(int id);
        public Task<IEnumerable<TagVM>> GetAllAsync();
        public Task<TagVM?> GetAsync(int id);
        public Task<MultiSelectList> GetMultiSelectList(IEnumerable<int>? selected = null);
        public Task<bool> UpdateAsync(TagVM model);

        #endregion



        #region Web

        public Task<IEnumerable<SelectListVM>> GetAllLightAsync(string language);

        #endregion


    }
}
