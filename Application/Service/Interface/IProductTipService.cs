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
    public interface IProductTipService : IService
    {
      public   Task<bool> AddAsync(ProductTipVM model);
        public Task<bool> AnyAsync(int id);
        public Task<bool> DeleteAsync(int id);
        public Task<IEnumerable<ProductTipVM>> GetAllAsync(int ProductId);
        public  Task<ProductTipVM?> GetAsync(int id);
        public Task<SelectList> GetSelectListAsync(int? selectedId = null);
        public Task<bool> UpdateAsync(ProductTipVM model);
    }
}
