using Application.Service.Interface.Base;
using Application.ViewModels.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface IReviewTipService : IService
    {
       public Task<bool> AddAsync(ReviewTipVM model);
        public Task<bool> AnyAsync(int id);
        public Task<bool> DeleteAsync(int id);
        public Task<IEnumerable<ReviewTipVM>?> GetAllAsync();
        public Task<ReviewTipVM?> GetAsync(int id);
        public Task<bool> UpdateAsync(ReviewTipVM model);
    }
}
