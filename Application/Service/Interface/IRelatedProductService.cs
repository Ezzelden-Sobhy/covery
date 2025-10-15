using Application.Service.Interface.Base;
using Application.ViewModels.Product;
using Domain.Models.Product;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface IRelatedProductService : IService
    {
        #region Dashboard
        public Task<JqueryDataTablesPagedResults<ProductViewModel>> UnAssignedProductsLoadTable(JqueryDataTablesParameters table, int productId, int? selectedProductId = null, int? category = null, int? brand = null);
        public Task<JqueryDataTablesPagedResults<ProductViewModel>> AssignedProductsLoadTable(JqueryDataTablesParameters table, int id);
        public Task<bool> RemoveProductsFromParentProductAsync(int id, List<int> productIds);
        public Task<bool> AddProductsToParentProductAsync(int id, List<int> productIds);


        public Task<RelatedProducts?> Get(int id);
        public Task<bool> Update(RelatedProductVM productVM);
        #endregion


    }
}
