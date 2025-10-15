using Application.Filter.Base;
using Application.Service.Interface.Base;
using Application.ViewModels.Attributes;
using Application.ViewModels.Category;
using Application.ViewModels.HomePage;
using Application.ViewModels.Product;
using DocumentFormat.OpenXml.Bibliography;
using Domain.Models.OdooVM;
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
    public interface IProductService : IService
    {

        #region Dashboard

        public Task<bool> AddAsync(ProductVM model);
        public Task<bool> AnyAsync(int id);
        public Task<bool> DeleteAsync(int id);
        public Task<IEnumerable<ProductViewModel>> GetAllAsync();
        public Task<ProductVM?> GetAsync(int id);
        public Task<JqueryDataTablesPagedResults<ProductViewModel>> GetDataTableAsync(JqueryDataTablesParameters table);
        public Task<bool> UpdateAsync(ProductVM model);
        public Task<IEnumerable<SelectListVM>> GetProductsSelectList(List<int> selectedProductIds, int? productId);
        public Task<IEnumerable<int>> GetCategoryIds();
        public Task<bool> UpdateLowestPriceAsync(int productId);


        #endregion




        #region  Web 
        public Task<List<int>?> GetProductIdsByCategoryIds( HashSet<int> catIds);
        public Task<List<int>?> GetProductIdsBySectionId( int sId);
        public IQueryable<SectionProductLightVM>? GetProductsDtoAsync(string language, List<int>? catIds = null, int? setId = null, string? search = null, string? userId = null, List<string>? filterNames = null , int? tagId = null);
        public Task<ProductDetailsLightVM?> GetProductDetailsAsync(int id, string language , string? userId = null);
        public Task<List<ProductAttributeMappingDto>> GetProductAttributesAsync(List<int> productIds , string language = "en");
        public Task<List<ProductAttributeFilterMappingDto>?> GetProductAttributesFilterAsync(int? catId, int? secId);
        public Task<List<ProductAttributeFilterMappingDto>> GetProductAttributesFilterAsync(List<int> productIds , string language = "en");
        public Task<(decimal price, string availability)> CalculateProductPriceAsync(int productId, List<int>? selectedAttributeValueIds = null);



        #endregion



        #region Odoo

        public Task<OdooProduct?> GetByIdAsync(int id);

        #endregion


    }
}
