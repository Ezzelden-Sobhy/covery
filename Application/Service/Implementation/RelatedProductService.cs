using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Category;
using Application.ViewModels.Product;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.UnitOfWork;

using Domain.Models;
using Domain.Models.Product;
using Domain.Models.Sections;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace Application.Service.Implementation
{
    public class RelatedProductService : ServiceBase<RelatedProducts> , IRelatedProductService
    {
        private readonly UnitOfWork _UoW;
        private readonly IMapper  _mapper;
        private readonly IProductService  _productService;

        public RelatedProductService(IMapper mapper, UnitOfWork uoW, IProductService productService)
        {
            _mapper = mapper;
            _UoW = uoW;
            _productService = productService;
        }


        #region Dashboard


        public async Task<bool> AddProductsToParentProductAsync(int id, List<int> productIds)
        {
            try
            {
                var result = await _UoW.ProductRepository.Any(e => e.Id == id && !e.Deleted);
                if (result)
                {
                    var products = productIds.Select(e => new RelatedProducts()
                    {
                        ParentProductId = id,
                        RelatedProductId = e,
                        DisplayOrder = 10,
                    });
                    await _UoW.RelatedProductRepository.AddRangeAsync(products);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        PushLog(Message(CommandResultType.CreationSuccess));
                        return true;
                    }
                    PushLog(Message(CommandResultType.CreationFailed));
                    return false;
                }

            }
            catch (Exception ex)
            {
            }
            return false;
        }

        public async Task<bool> RemoveProductsFromParentProductAsync(int id, List<int> productIds)
        {
            try
            {
                var result = await _UoW.ProductRepository.GetFirstAsync(m => m.Id == id && !m.Deleted);
                if (result != null)
                {

                    var relatedProducts = await _UoW.RelatedProductRepository.GetAsync(m => result.Id == m.ParentProductId && m.RelatedProductId != null && productIds.Contains((int)m.RelatedProductId), isTracked: false);

                    _UoW.RelatedProductRepository.DeleteRange(relatedProducts);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        PushLog(Message(CommandResultType.DeleteSuccess));
                        return true;
                    }
                    PushLog(Message(CommandResultType.DeleteFailed));
                    return false;
                }

            }
            catch (Exception ex)
            {
            }
            return false;
        }

        public async Task<JqueryDataTablesPagedResults<ProductViewModel>> AssignedProductsLoadTable(JqueryDataTablesParameters table, int id)
        {
            var searchQuery = table?.Search?.Value?.ToLower() ;

            return await _UoW.ProductRepository.GetDataTableProjectionAsync<ProductViewModel>(
                query: query =>
                {
                    var filteredQuery = query.Where(e =>
                        e.RelatedProduct != null &&
                        e.RelatedProduct.Any(e => e.ParentProductId == id)
                    );

                    // Only apply the search filter if a search query is provided
                    if (!string.IsNullOrWhiteSpace(searchQuery))
                    {
                        filteredQuery = filteredQuery.Where(e =>
                            e.ArName.ToLower().Contains(searchQuery) ||
                            e.EnName.ToLower().Contains(searchQuery) ||
                            e.ProductCategories.Any(c => c.Category.EnName.ToLower().Contains(searchQuery)) ||
                            e.Brand.EnName.ToLower().Contains(searchQuery)
                        );
                    }

                    return filteredQuery;
                },
                table: table,
                config: _mapper.ConfigurationProvider
            );
        }

        public async Task<JqueryDataTablesPagedResults<ProductViewModel>> UnAssignedProductsLoadTable(  JqueryDataTablesParameters table, int productId,  int? selectedProductId = null, int? category = null,  int? brand = null)
        {
            var searchQuery = table?.Search?.Value?.ToLower() ?? string.Empty;

            var relatedProductIds = await _UoW.RelatedProductRepository
                .GetQuery()
                .Where(e => e.ParentProductId == productId || e.RelatedProductId == productId)
                .Select(e => e.RelatedProductId)
                .ToListAsync();
            relatedProductIds.Add(productId);

            var result = await _UoW.ProductRepository.GetDataTableProjectionAsync<ProductViewModel>(
                query: query =>
                {
                    var filteredQuery = query
                        .Where(e =>
                            !e.Deleted &&
                            !relatedProductIds.Contains(e.Id) &&
                            e.Id != selectedProductId &&
                            (category == null || e.ProductCategories.Any(c => c.CategoryId == category)) &&
                            (brand == null || e.BrandId == brand)
                        );

                    // Only apply the search filter if a search query is provided
                    if (!string.IsNullOrWhiteSpace(searchQuery))
                    {
                        filteredQuery = filteredQuery.Where(e =>
                            e.ArName.ToLower().Contains(searchQuery) ||
                            e.EnName.ToLower().Contains(searchQuery) ||
                            e.ProductCategories.Any(c => c.Category.EnName.ToLower().Contains(searchQuery)) ||
                            e.Brand.EnName.ToLower().Contains(searchQuery)
                        );
                    }

                    return filteredQuery
                        .OrderByDescending(e => e.DisplayOrder)
                        .ThenByDescending(e => e.Id);
                },
                table: table,
                config: _mapper.ConfigurationProvider
            );

            return result;
        }




        public async Task<bool> Update(RelatedProductVM model)
        {
            try
            {
                var gallery = await _UoW.RelatedProductRepository.GetQuery().Where(e => model.Id == e.Id ).FirstOrDefaultAsync();
                if (gallery != null)
                {

                    gallery.RelatedProductId = model.RelatedProductId;
                    gallery.ParentProductId = model.ParentProductId;
                    gallery.DisplayOrder = model.DisplayOrder;
                    gallery.Hidden = model.Hidden;
                    gallery.UpdatedOnUtc = Extantion.AddUtcTime();

                    _UoW.RelatedProductRepository.Update(gallery);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        PushLog(Message(CommandResultType.UpdateSuccess));
                        return true;
                    }
                }

            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.UpdateFailed));

            return false;
        }

        public async Task<RelatedProducts?> Get(int id)
        {
            return await _UoW.RelatedProductRepository.GetFirstAsync(e => e.Id == id);
        }

        #endregion

    }
}
