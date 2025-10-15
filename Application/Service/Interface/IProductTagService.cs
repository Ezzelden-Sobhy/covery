using Application.Service.Interface.Base;
using Application.ViewModels.Product;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface IProductTagService : IService
    {
      public   Task<bool> AddAsync(ProductTagVM model);
        public Task<bool> AnyAsync(int id);
        public Task<bool> DeleteAsync(int id);
        public Task<IEnumerable<ProductTagVM>> GetAllAsync(int ProductId);
        public Task<ProductTagVM?> GetAsync(int id);
        public Task<SelectList> GetSelectListAsync(int? selectedId = null);
        public Task<bool> UpdateAsync(ProductTagVM model);
    }
}
