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
    public interface IProductAttributeValueService : IService
    {

        #region Dashboard
        public Task<bool> AddAsync(ProductAttributeValueVM model);
        public Task<bool> AnyAsync(int id);
        public Task<bool> DeleteAsync(int id);
        public Task<IEnumerable<ProductAttributeValueVM>?> GetAllAsync(int productAttributeMappingId);
        public Task<ProductAttributeValueVM?> GetAsync(int id);
        public Task<bool> UpdateAsync(ProductAttributeValueVM model);

        #endregion

        public Task<IEnumerable<ProductAttributeValue>> GetByIdsAsync(IEnumerable<int> ids);
        public Task<IEnumerable<ProductAttributeValue>> GetValuesByMappingIdAsync(int mappingId);

    }
}
