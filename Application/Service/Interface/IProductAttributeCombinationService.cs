using Application.Service.Interface.Base;
using Application.ViewModels.Attributes;
using Domain.Models.AttributeCombination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface IProductAttributeCombinationService : IService
    {
     public   Task<bool> AddAsync(ProductAttributeCombinationViewModel model);
        public Task<bool> DeleteAsync(int id);
        public Task<IEnumerable<ProductAttributeCombinationViewModel>?> GetAllAsync(int productId);
        public Task<ProductAttributeCombinationViewModel?> GetByIdAsync(int id);
        public Task<bool> UpdateAsync(ProductAttributeCombinationViewModel model);

        public Task<bool> CombinationExistsAsync(int productId, List<int> selectedAttributeValueIds, int? excludeCombinationId = null);

        public Task<int> GenerateAllCombinationsAsync(int productId);

    }
}
