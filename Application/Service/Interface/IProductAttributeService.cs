using Application.Service.Interface.Base;
using Application.ViewModels.Attributes;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface IProductAttributeService : IService
    {
        #region Dashboard
        public Task<bool> AddAsync(ProductAttributeVM model);
        public Task<bool> AnyAsync(int id);
        public Task<bool> DeleteAsync(int id);
        public Task<IEnumerable<ProductAttributeVM>?> GetAllAsync();
        public Task<ProductAttributeVM?> GetAsync(int id);
        public Task<SelectList> GetSelectListAsync(int productId, int? selectedId = null);
        public Task<bool> UpdateAsync(ProductAttributeVM model);

        #endregion

    }
}
