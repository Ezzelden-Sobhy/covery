using Application.Service.Interface.Base;
using Application.ViewModels.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface IPredefinedProductAttributeValueService : IService
    {

         #region Dashboard
        public Task<bool> AddAsync(PredefinedProductAttributeValueVM model);
        public Task<bool> AnyAsync(int id);
        public Task<bool> DeleteAsync(int id);
        public Task<IEnumerable<PredefinedProductAttributeValueVM>?> GetAllAsync(int productAttributeId);
        public Task<PredefinedProductAttributeValueVM?> GetAsync(int id);
        public Task<bool> UpdateAsync(PredefinedProductAttributeValueVM model);

        #endregion 


    }
}
