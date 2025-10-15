using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Category;
using Application.ViewModels.Product;
using AutoMapper;
using Data.UnitOfWork;

using Domain.Models;
using Domain.Models.Product;
using Domain.Models.Sections;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace Application.Service.Implementation
{
    public class SectionProductService : ServiceBase<SectionProduct> , ISectionProductService
    {
        private readonly UnitOfWork _UoW;
        private readonly IMapper  _mapper;
        private readonly IProductService  _productService;

        public SectionProductService(IMapper mapper, UnitOfWork uoW, IProductService productService)
        {
            _mapper = mapper;
            _UoW = uoW;
            _productService = productService;
        }


        #region Dashboard

        public async Task<bool> Update(SectionProductVM model)
        {
            try
            {
                var result = await _UoW.SectionProductRepository.GetQuery().Where(e => model.Id == e.Id ).FirstOrDefaultAsync();
                if (result != null)
                {

                    result.ProductId = model.ProductId;
                    result.DisplayOrder = model.DisplayOrder;
                    result.Hidden = model.Hidden;
                    result.UpdatedOnUtc = Extantion.AddUtcTime();

                    _UoW.SectionProductRepository.Update(result);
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

        public async Task<SectionProduct?> Get(int id)
        {
            return await _UoW.SectionProductRepository.GetFirstAsync(e => e.Id == id);
        }

        public async Task<bool> AddProductsToSectionAsync(int id, List<int> productIds)
        {
            try
            {
                var section = await _UoW.SectionRepository.Any(e => e.Id == id && !e.Deleted);
                if (section)
                {
                    var products = productIds.Select(e => new SectionProduct()
                    {
                        SectionId = id,
                        ProductId = e,
                        DisplayOrder = 10,
                    });
                    await _UoW.SectionProductRepository.AddRangeAsync(products);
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

        public async Task<bool> RemoveProductsFromSectionAsync(int id, List<int> productIds)
        {
            try
            {
                var section = await _UoW.SectionRepository.GetFirstAsync(m => m.Id == id && !m.Deleted);
                if (section != null)
                {

                    var sectionProducts = await _UoW.SectionProductRepository.GetAsync(m => section.Id == m.SectionId && m.ProductId != null && productIds.Contains((int)m.ProductId)  , isTracked: false);


                    _UoW.SectionProductRepository.DeleteRange(sectionProducts);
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

        public async Task<JqueryDataTablesPagedResults<ProductViewModel>> AssignedProductsLoadTable(  JqueryDataTablesParameters table,   int id)
        {
            var searchQuery = table?.Search?.Value?.ToLower() ;

            var result = await _UoW.ProductRepository.GetDataTableProjectionAsync<ProductViewModel>(
                query: query =>
                {
                    var filteredQuery = query.Where(e =>
                        e.SectionProducts != null &&
                        e.SectionProducts.Any(sp => sp.SectionId == id)
                    );

                    // Apply the search filter only if a search query is provided
                    if (!string.IsNullOrWhiteSpace(searchQuery))
                    {
                        filteredQuery = filteredQuery.Where(e =>
                            e.ArName.ToLower().Contains(searchQuery) ||
                            e.EnName.ToLower().Contains(searchQuery) ||
                            e.ProductCategories.Any(c => c.Category.EnName.ToLower().Contains(searchQuery)) ||
                            e.Brand.EnName.ToLower().Contains(searchQuery)
                        );
                    }

                    filteredQuery = filteredQuery
                        .OrderByDescending(e => e.DisplayOrder)
                        .ThenByDescending(e => e.Id);

                    return filteredQuery;
                },
                table: table,
                config: _mapper.ConfigurationProvider
            );

            return result;
        }


        public async Task<JqueryDataTablesPagedResults<ProductViewModel>> UnAssignedProductsLoadTable( JqueryDataTablesParameters table,  int sectionId,  int? group = null,  int? brand = null)
        {
            var sectionProductIds = await _UoW.SectionProductRepository
                .GetQuery()
                .Where(sp => sp.SectionId == sectionId)
                .Select(sp => sp.ProductId)
                .ToListAsync();

            var searchQuery = table?.Search?.Value?.ToLower() ;

            var result = await _UoW.ProductRepository.GetDataTableProjectionAsync<ProductViewModel>(
                query: query =>
                {
                    var filteredQuery = query
                        .Where(e => !e.Deleted &&
                                    !sectionProductIds.Contains(e.Id) &&
                                    (group == null || e.ProductCategories.Any(c => c.CategoryId == group)) &&
                                    (brand == null || e.BrandId == brand)
                        );

                    // Apply the search filter only if a search query is provided
                    if (!string.IsNullOrWhiteSpace(searchQuery))
                    {
                        filteredQuery = filteredQuery.Where(e =>
                            e.ArName.ToLower().Contains(searchQuery) ||
                            e.EnName.ToLower().Contains(searchQuery) ||
                            e.ProductCategories.Any(c => c.Category.EnName.ToLower().Contains(searchQuery)) ||
                            e.Brand.EnName.ToLower().Contains(searchQuery)
                        );
                    }

                    filteredQuery = filteredQuery
                        .OrderByDescending(e => e.DisplayOrder)
                        .ThenByDescending(e => e.Id);

                    return filteredQuery;
                },
                table: table,
                config: _mapper.ConfigurationProvider
            );

            return result;
        }

        #endregion

    }
}
