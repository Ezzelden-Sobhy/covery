using Application.Service.Interface.Base;
using Application.ViewModels.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface IWarehouseService : IService
    {
        public Task<bool> AddAsync(WarehouseVM warehouseVM);
        public Task<bool> AnyAsync(int id);
        public Task<bool> DeleteAsync(int id);
        public Task<IEnumerable<WarehouseVM>?> GetAllAsync();
        public Task<WarehouseVM?> GetAsync(int id);
        public Task<bool> UpdateAsync(WarehouseVM warehouseVM);
    }
}
