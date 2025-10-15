using Application.Service.Interface.Base;
using Application.ViewModels.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface ITipService : IService
    {
       public Task<bool> AddAsync(TipVM model);
        public Task<bool> AnyAsync(int id);
        public Task<bool> DeleteAsync(int id);
        public Task<IEnumerable<TipVM>> GetAllAsync();
        public Task<TipVM?> GetAsync(int id);
        public Task<bool> UpdateAsync(TipVM model);
    }
}
