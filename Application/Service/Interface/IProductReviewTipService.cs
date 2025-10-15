using Application.Service.Interface.Base;
using Application.ViewModels.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface IProductReviewTipService : IService
    {
       public Task<bool> AddAsync(ProductReviewTipVM model);
        public Task<bool> AnyAsync(int id);
        public Task<bool> DeleteAsync(int id);
        public Task<IEnumerable<ProductReviewTipVM>?> GetAllAsync(int productId);
        public Task<ProductReviewTipVM?> GetAsync(int id);
        public Task<bool> UpdateAsync(ProductReviewTipVM model);
    }
}
