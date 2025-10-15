using Application.Helper;
using Application.Service.Interface.Base;
using Application.ViewModels;
using Application.ViewModels.Warehouse;
using Domain.Models.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface IWarehouseStockService : IService
    {
       public Task<ServiceResult> CreateWarehouseStockForProductAttributeCombination(int warehouseId, int productId, int stockQuantity, int? productAttributeCombinationId = null);
        public Task<IEnumerable<KeyValue>> GetProductsByCategoryId( int? categoryId = null, string? searchText = null);


        public Task<ServiceResult> UpdateWarehouseStock(int warehouseStockId, WarehouseStockDto warehouseStockDto);
        public Task<IEnumerable<WarehouseStockDto>> GetAssignedWarehouseStockByProductIdAsync(int warehouseId, int? productId = null, string? searchText = null);
        public Task<WarehouseStockDto> GetWarehouseStockById(int warehouseStockId);
        public Task<IEnumerable<KeyValue>> GetWarehouseProductsByCategoryIdAsync(int? categoryId = null, int? warehouseId = null, string? txt = null);
        public Task<IEnumerable<WarehouseStockDto>> GetUnassignedProductAttributeCombinationByProductIdAsync(int warehouseId, int productId);
        public Task<IEnumerable<WarehouseStockDto>> GetProductStockOptionsAsync(int warehouseId, int productId, string? searchText = null);


       public Task<List<WarehouseStockDto>> GetWarehouseStocksByWarehouse(int warehouseId);
        public Task<ServiceResult> AddProductAttributeCombinationToWarehouse(int warehouseId, ProductAttributeCombinationDto combinationDto);

        public Task<bool> DeleteAssignedWarehouseStockFromWarehouseAsync(int id);


    }
}
