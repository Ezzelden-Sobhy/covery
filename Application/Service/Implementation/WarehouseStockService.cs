using Application.Helper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Attributes;
using Application.ViewModels.Users;
using Application.ViewModels.Warehouse;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.Context;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.AttributeCombination;
using Domain.Models.Product;
using Domain.Models.Warehouse;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace Application.Service.Implementation
{
    public class WarehouseStockService : ServiceBase<WarehouseStock>, IWarehouseStockService
    {
        private readonly ReadDBContext _context;

        private readonly IMapper _mapper;
        private readonly IProductService _productService;
        private readonly UnitOfWork _UoW;
        private readonly ILogger<ProductAttributeCombinationService> _logger;

        public WarehouseStockService(IMapper mapper, UnitOfWork uoW, ILogger<ProductAttributeCombinationService> logger,
            ReadDBContext context, IProductService productService)
        {
            _mapper = mapper;
            _UoW = uoW;
            _logger = logger;
            _context = context;
            _productService = productService;
        }


        public async Task<ServiceResult> CreateWarehouseStockForProductAttributeCombination(int warehouseId,
            int productId, int stockQuantity, int? productAttributeCombinationId = null)
        {
            try
            {
                var warehouse = await _UoW.WarehouseyRepository.GetFirstAsync(w => w.Id == warehouseId);

                if (warehouse == null)
                    return ServiceResult.Failure("Warehouse not found");

                if (productAttributeCombinationId != null)
                {
                    var productAttributeCombination =
                        await _UoW.ProductAttributeCombinationRepository.GetFirstAsync(e =>
                            e.Id == productAttributeCombinationId);
                    if (productAttributeCombination == null)
                        return ServiceResult.Failure("Product Attribute Combination not found");
                }


                var newWarehouseStock = new WarehouseStock
                {
                    WarehouseId = warehouseId,
                    ProductAttributeCombinationId = productAttributeCombinationId,
                    ProductId = productId,
                    StockQuantity = stockQuantity,
                    AvailableQuantity = stockQuantity,
                    SavedQuantity = 0
                };

                await _UoW.WarehouseStockRepository.AddAsync(newWarehouseStock);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.CreationSuccess));
                }

                return ServiceResult.Success("Warehouse stock created successfully");
            }
            catch (Exception ex)
            {
                PushLog(Message(CommandResultType.CreationFailed));

                return ServiceResult.Failure("An error occurred while creating warehouse stock");
            }
        }


        public async Task<IEnumerable<KeyValue>> GetProductsByCategoryId(int? categoryId = null,
            string? searchText = null)
        {
            var query = _UoW.ProductRepository.GetQuery();

            if (categoryId.HasValue)
            {
                query = query.Where(s => s.ProductCategories.Any(e => e.CategoryId == categoryId.Value));
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var lowerSearchText = searchText.ToLower();
                query = query.Where(e => e.EnName.ToLower().Contains(lowerSearchText) ||
                                         e.ArName.ToLower().Contains(lowerSearchText));
            }

            var result = await query
                .ProjectTo<KeyValue>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return result;
        }


        public async Task<ServiceResult> UpdateWarehouseStock(int warehouseStockId, WarehouseStockDto warehouseStockDto)
        {
            try
            {
                var existingStock = await _UoW.WarehouseStockRepository.GetFirstAsync(ws => ws.Id == warehouseStockId);

                if (existingStock == null)
                    return ServiceResult.Failure("Warehouse stock not found");


                existingStock.StockQuantity = warehouseStockDto.StockQuantity;
                existingStock.AvailableQuantity = warehouseStockDto.AvailableQuantity;
                existingStock.SavedQuantity = warehouseStockDto.SavedQuantity;

                _UoW.WarehouseStockRepository.Update(existingStock);
                await _UoW.SaveChangesAsync(isTransaction: false);
                return ServiceResult.Success("Warehouse stock updated successfully");
            }
            catch (Exception ex)
            {
                return ServiceResult.Failure("An error occurred while updating warehouse stock");
            }
        }

        public async Task<WarehouseStockDto> GetWarehouseStockById(int warehouseStockId)
        {
            var stock = await _UoW.WarehouseStockRepository.GetQuery()
                .Where(e => e.Id == warehouseStockId)
                .ProjectTo<WarehouseStockDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            return stock;
        }

        public async Task<IEnumerable<KeyValue>> GetWarehouseProductsByCategoryIdAsync(int? categoryId = null,
            int? warehouseId = null, string? txt = null)
        {
            var result = await _UoW.ProductRepository.GetQuery()
                .Where(s => s.WarehouseStock.Any(e => e.WarehouseId == warehouseId) &&
                            (string.IsNullOrWhiteSpace(txt) || s!.EnName.Contains(txt.Trim().ToLower())) &&
                            (categoryId == null || s!.ProductCategories.Any(e => e.CategoryId == categoryId)))
                .ProjectTo<KeyValue>(_mapper.ConfigurationProvider)
                .ToListAsync();


            return result;
        }


        public async Task<IEnumerable<WarehouseStockDto>> GetAssignedWarehouseStockByProductIdAsync(int warehouseId,
            int? productId = null, string? searchText = null)
        {
            try
            {
                var query = _UoW.WarehouseStockRepository.GetQuery()
                    .Where(e => e.WarehouseId == warehouseId);

                if (productId.HasValue)
                {
                    query = query.Where(e => e.ProductId == productId);
                }

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    var lowerSearchText = searchText.ToLower();
                    query = query.Where(e => e.Product.EnName.ToLower().Contains(lowerSearchText) ||
                                             (e.ProductAttributeCombination != null &&
                                              e.ProductAttributeCombination.CombinationValuesNames != null &&
                                              e.ProductAttributeCombination.CombinationValuesNames.ToLower()
                                                  .Contains(lowerSearchText)));
                }

                var result = await query
                    .ProjectTo<WarehouseStockDto>(_mapper.ConfigurationProvider)
                    .ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while fetching warehouse stock by product ID.", ex);
            }
        }


        public async Task<bool> DeleteAssignedWarehouseStockFromWarehouseAsync(int id)
        {
            try
            {
                var result = await _UoW.WarehouseStockRepository.GetByIdAsync(id);
                if (result != null)
                {
                    result.Deleted = true;
                    _UoW.WarehouseStockRepository.Update(result);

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

            PushLog(Message(CommandResultType.DeleteFailed));

            return false;
        }


        public async Task<ServiceResult> AddProductAttributeCombinationToWarehouse(int warehouseId,
            ProductAttributeCombinationDto combinationDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (combinationDto.CombinationValues == null || !combinationDto.CombinationValues.Any())
                {
                    return ServiceResult.Failure("At least one attribute value is required");
                }

                var product = await _UoW.ProductRepository
                    .GetFirstAsync(p => p.Id == combinationDto.ProductId);

                if (product == null)
                    return ServiceResult.Failure("Product not found");


                // Create Warehouse Stock Entry
                var warehouseStock = new WarehouseStock
                {
                    WarehouseId = warehouseId,
                    ProductAttributeCombinationId = combinationDto.Id,
                    StockQuantity = combinationDto.StockQuantity,
                    AvailableQuantity = combinationDto.StockQuantity,
                    SavedQuantity = 0
                };

                _UoW.WarehouseStockRepository.Add(warehouseStock);

                await _UoW.SaveChangesAsync(isTransaction: false);

                await transaction.CommitAsync();

                return ServiceResult.Success("Attribute Combination added successfully");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error adding Product Attribute Combination");
                return ServiceResult.Failure("An error occurred while adding the combination");
            }
        }

        public async Task<List<WarehouseStockDto>> GetWarehouseStocksByWarehouse(int warehouseId)
        {
            var stocks = await _UoW.WarehouseStockRepository.GetQuery()
                .Include(e => e.Warehouse)
                .Include(e => e.ProductAttributeCombination)
                .Include(e => e.Product)
                .Where(e => e.WarehouseId == warehouseId)
                .ToListAsync();

            return stocks.Select(stock => new WarehouseStockDto
            {
                Id = stock.Id,
                ProductAttributeCombinationId = stock.ProductAttributeCombinationId,
                ProductId = stock.ProductId,
                ProductName = stock.Product.EnName,
                Price = stock.ProductAttributeCombination.Price,
                StockQuantity = stock.StockQuantity,
                AvailableQuantity = stock.AvailableQuantity,
                SavedQuantity = stock.SavedQuantity
            }).ToList();
        }


        public async Task<IEnumerable<WarehouseStockDto>> GetProductStockOptionsAsync(int warehouseId, int productId,
            string? searchText = null)
        {
            var product = await _UoW.ProductRepository.GetQuery()
                .Include(p => p.ProductAttributeMappings)
                .ThenInclude(e => e.AttributeValues)
                .Include(p => p.ProductAttributeCombinations)
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
                return Enumerable.Empty<WarehouseStockDto>();


            var query = _UoW.WarehouseStockRepository.GetQuery()
                .Where(ws =>
                    ws.WarehouseId == warehouseId && (ws.ProductId == productId ||
                                                      ws.ProductAttributeCombination.ProductId == productId));


            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var lowerSearchText = searchText.ToLower();
                query = query.Where(ws => ws.Product.EnName.ToLower().Contains(lowerSearchText) ||
                                          ws.ProductAttributeCombination.CombinationValuesNames.ToLower()
                                              .Contains(lowerSearchText));
            }

            var existingStock = await query.ToListAsync();


            // Scenario 1: Product has combinations
            if (product.ProductAttributeCombinations?.Any() == true)
            {
                return await GetUnassignedProductAttributeCombinationByProductIdAsync(warehouseId, productId);
            }
            // Scenario 2: Product do not have combinations 
            else
            {
                return await GetSimpleProductStockOptionAsync(product, existingStock);
            }
        }

        private async Task<IEnumerable<WarehouseStockDto>> GetProductWithAttributesStockOptionsAsync(
            Domain.Models.Product.Product product, List<WarehouseStock> existingStock)
        {
            if (existingStock.Any(s =>
                    s.ProductId == product.Id && !s.ProductAttributeCombinationId.HasValue && !s.Deleted && !s.Hidden))
                return Enumerable.Empty<WarehouseStockDto>();

            decimal totalPrice = product.Price.ProductPrice.Value;
            foreach (var mapping in product.ProductAttributeMappings.Where(e => !e.Deleted && !e.Hidden))
            {
                var selectedValue = mapping.AttributeValues.FirstOrDefault(e => e.IsPreSelected)
                                    ?? mapping.AttributeValues.OrderBy(e => e.Price).FirstOrDefault();
                if (selectedValue != null)
                {
                    totalPrice += selectedValue.Price;
                }
            }

            return new List<WarehouseStockDto>
            {
                new WarehouseStockDto
                {
                    ProductId = product.Id,
                    Price = totalPrice,
                    ProductName = product.EnName,
                }
            };
        }

        private async Task<IEnumerable<WarehouseStockDto>> GetSimpleProductStockOptionAsync(
            Product product, List<WarehouseStock> existingStock)
        {
            if (existingStock.Any(s => s.ProductId == product.Id && !s.Deleted && !s.Hidden))
                return Enumerable.Empty<WarehouseStockDto>();

            return new List<WarehouseStockDto>
            {
                new ()
                {
                    ProductId = product.Id,
                    Price = product.Price.ProductPrice.Value,
                    ProductName = product.EnName,
                    Published = product.Published,
                }
            };
        }

        public async Task<IEnumerable<WarehouseStockDto>> GetUnassignedProductAttributeCombinationByProductIdAsync(
            int warehouseId, int productId)
        {
            var existingStock = await _UoW.WarehouseStockRepository
                .GetQuery()
                .Where(e => e.WarehouseId == warehouseId && e.ProductId == productId)
                .Select(e => e.ProductAttributeCombinationId)
                .ToListAsync();

            var result = await _UoW.ProductAttributeCombinationRepository
                .GetQuery()
                .Where(e => e.ProductId == productId && !e.Deleted && !e.Hidden && !existingStock.Contains(e.Id))
                .ProjectTo<WarehouseStockDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return result;
        }
    }
}