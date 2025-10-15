using Application.Service.Interface.Base;
using Application.ViewModels.Attributes;
using Domain.Models.ProductAttributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface IProductAttributeMappingService : IService
    {

        #region Dashboard
        public Task<bool> AddAsync(ProductAttributeMappingVM model);
        public Task<bool> AnyAsync(int id);
        public Task<IEnumerable<int>> AssignedAttributeIds(int productId);
        public Task<bool> DeleteAsync(int id);
        public Task<IEnumerable<ProductAttributeMappingVM>?> GetAllAsync(int productId);
        public Task<ProductAttributeMappingVM?> GetAsync(int id);
        public Task<AttributeType?> GetAttributeTypeAsync(int ProductAttributeMappingId);
        public Task<bool> UpdateAsync(ProductAttributeMappingVM model);

        #endregion


        #region Combination
        public Task<ICollection<ProductAttributeMapping>> GetByProductIdAsync(int productId);

        #endregion


    }
}
