using Application.Service.Interface.Base;
using Application.ViewModels;
using Application.ViewModels.Product;
using Domain.Models.Product;
using Domain.Models.Sections;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface ISectionProductService : IService
    {
        #region Dashboard
        public Task<SectionProduct?> Get(int id);
        public Task<bool> Update(SectionProductVM model);
        public Task<JqueryDataTablesPagedResults<ProductViewModel>> UnAssignedProductsLoadTable(JqueryDataTablesParameters table, int sectionId , int? group = null, int? brand = null);
        public Task<JqueryDataTablesPagedResults<ProductViewModel>> AssignedProductsLoadTable(JqueryDataTablesParameters table, int id);
        public Task<bool> AddProductsToSectionAsync(int id, List<int> productIds);
        public  Task<bool> RemoveProductsFromSectionAsync(int id, List<int> productIds);

        #endregion

    }
}
