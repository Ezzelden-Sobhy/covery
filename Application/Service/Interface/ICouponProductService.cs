using Application.Service.Interface.Base;
using Application.ViewModels.Product;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface ICouponProductService : IService
    {
       public Task<bool> AddProductsAsync(int id, List<int> productIds);
        public Task<bool> RemoveProductsAsync(int id, List<int> productIds);
        public Task<JqueryDataTablesPagedResults<ProductViewModel>> AssignedProductsLoadTable(JqueryDataTablesParameters table, int id);
        public Task<JqueryDataTablesPagedResults<ProductViewModel>> UnAssignedProductsLoadTable(JqueryDataTablesParameters table, int Id, int? group = null, int? brand = null);
    }
}
