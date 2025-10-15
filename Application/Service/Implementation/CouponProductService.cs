using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Category;
using Application.ViewModels.Coupon;
using Application.ViewModels.Product;
using AutoMapper;
using Data.UnitOfWork;

using Domain.Models;
using Domain.Models.Coupon;
using Domain.Models.Product;
using Domain.Models.Sections;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace Application.Service.Implementation
{
    public class CouponProductService : ServiceBase<CouponProductService> , ICouponProductService
    {
        private readonly UnitOfWork _UoW;
        private readonly IMapper  _mapper;
        private readonly IProductService  _productService;

        public CouponProductService(IMapper mapper, UnitOfWork uoW, IProductService productService)
        {
            _mapper = mapper;
            _UoW = uoW;
            _productService = productService;
        }


        #region Dashboard

        public async Task<bool> AddProductsAsync(int id, List<int> productIds)
        {
            try
            {
                var couponCode = await _UoW.CouponCodeRepository.Any(e => e.Id == id && !e.Deleted);
                if (couponCode)
                {
                    var products = productIds.Select(e => new CouponCodeWithProduct()
                    {
                        CouponCodeId = id,
                        ProductId = e,
                        DisplayOrder = 10,
                    });
                    await _UoW.CouponCodeWithProductRepository.AddRangeAsync(products);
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
        public async Task<bool> RemoveProductsAsync(int id, List<int> productIds)
        {
            try
            {
                var section = await _UoW.CouponCodeRepository.GetFirstAsync(m => m.Id == id && !m.Deleted);
                if (section != null)
                {

                    var couponCodeProduct = await _UoW.CouponCodeWithProductRepository.GetAsync(m => section.Id == m.CouponCodeId && m.ProductId != null && productIds.Contains((int)m.ProductId)  , isTracked: false);


                    _UoW.CouponCodeWithProductRepository.DeleteRange(couponCodeProduct);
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
            var searchQuery = table?.Search?.Value?.ToLower() ?? string.Empty;

            var result = await _UoW.ProductRepository.GetDataTableProjectionAsync<ProductViewModel>(
                query: query =>
                {
                    query = query.Where(e =>
                        e.CouponCodeWithProducts != null &&
                        e.CouponCodeWithProducts.Any(sp => sp.CouponCodeId == id)
                    );

                    if (!string.IsNullOrWhiteSpace(searchQuery))
                    {
                        query = query.Where(e =>
                              e.ArName.ToLower().Contains(searchQuery) ||
                                e.EnName.ToLower().Contains(searchQuery) ||
                                e.ProductCategories.Any(c => c.Category.EnName.ToLower().Contains(searchQuery)) ||
                                e.Brand.EnName.ToLower().Contains(searchQuery)
                        );
                    }
                    query = query.OrderByDescending(e => e.DisplayOrder).ThenByDescending(e => e.Id);

                    return query;
                },
                table: table,
                config: _mapper.ConfigurationProvider
            );

            return result;
        }
        public async Task<JqueryDataTablesPagedResults<ProductViewModel>> UnAssignedProductsLoadTable(JqueryDataTablesParameters table, int Id, int? group = null, int? brand = null)
        {
            var productIds = await _UoW.CouponCodeWithProductRepository
                .GetQuery()
                .Where(sp => sp.CouponCodeId == Id)
                .Select(sp => sp.ProductId)
                .ToListAsync();

            var searchQuery = table?.Search?.Value?.ToLower() ?? string.Empty;

            var result = await _UoW.ProductRepository.GetDataTableProjectionAsync<ProductViewModel>(
                query: query =>
                {
                    query = query.Where(e => !e.Deleted && !productIds.Contains(e.Id));

                    if (!string.IsNullOrWhiteSpace(searchQuery))
                    {
                        query = query.Where(e =>
                              e.ArName.ToLower().Contains(searchQuery) ||
                                e.EnName.ToLower().Contains(searchQuery) ||
                                e.ProductCategories.Any(c => c.Category.EnName.ToLower().Contains(searchQuery)) ||
                                e.Brand.EnName.ToLower().Contains(searchQuery)
                        );
                    }
                    if (group != null)
                    {
                        query = query.Where(e => e.ProductCategories.Any(c => c.CategoryId == group));
                    }
                    if (brand != null)
                    {
                        query = query.Where(e => e.BrandId == brand);
                    }

                    query = query.OrderByDescending(e => e.DisplayOrder).ThenByDescending(e => e.Id);

                    return query;
                },
                table: table,
                config: _mapper.ConfigurationProvider
            );

            return result;
        }

        #endregion






    }
}
