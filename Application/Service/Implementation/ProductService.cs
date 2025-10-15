using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Product;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Product;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.EntityFrameworkCore;
using Application.ViewModels.Category;
using Data.Context;
using Application.ViewModels.HomePage;
using AutoMapper.QueryableExtensions;
using Application.ViewModels.Attributes;
using Domain.Models.OdooVM;
using Application.Service.Interface.Cache;
using Data.Service;
using Newtonsoft.Json;


namespace Application.Service.Implementation
{
    public class ProductService : ServiceBase<Product>, IProductService
    {
        private readonly IMapper _mapper;
        private readonly IReviewTipService _reviewTipService;
        private readonly ITipService _tipService;
        private readonly ICacheService _cache;

        private readonly UnitOfWork _UoW;
        private readonly WriteDbContext _writeDbContext;
        private readonly IConfigurationService _configurationService;

        public ProductService(IMapper mapper, UnitOfWork uoW, IReviewTipService reviewTipService,
            WriteDbContext writeDbContext,
            ITipService tipService, ICacheService cache, IConfigurationService configurationService)
        {
            _mapper = mapper;
            _UoW = uoW;
            _reviewTipService = reviewTipService;
            _writeDbContext = writeDbContext;
            _tipService = tipService;
            _cache = cache;
            _configurationService = configurationService;
        }


        #region Dashboard

        public async Task<IEnumerable<ProductViewModel>> GetAllAsync()
        {
            return await _UoW.ProductRepository.GetProjectionAsync<ProductViewModel>(
                config: _mapper.ConfigurationProvider,
                predicate: e => !e.Deleted);
        }

        public async Task<IEnumerable<int>> GetCategoryIds()
        {
            return await _UoW.ProductCategoryRepository.GetQuery().Select(e => e.CategoryId).ToListAsync();
        }

        public async Task<List<int>?> GetProductIdsByCategoryIds(HashSet<int> catIds)
        {
            var productsQuery = _UoW.ProductRepository.GetQuery()
                .Where(e =>
                    (e.Published && !e.Deleted && !e.Hidden)
                    && (e.Brand == null || (e.Brand != null && !e.Brand.Hidden && !e.Brand.Deleted))
                    && (e.TaxCategory == null ||
                        (e.TaxCategory != null && !e.TaxCategory.Hidden && !e.TaxCategory.Deleted))
                    && e.ProductCategories != null &&
                    e.ProductCategories.Any(e => catIds.Contains(e.CategoryId))
                );

            var ids = await productsQuery.Select(e => e.Id).Distinct().ToListAsync();
            return ids;
        }

        public async Task<List<int>?> GetProductIdsBySectionId(int sId)
        {
            var productsQuery = _UoW.ProductRepository.GetQuery()
                .Where(e =>
                    (e.Published && !e.Deleted && !e.Hidden)
                    && (e.Brand == null || (e.Brand != null && !e.Brand.Hidden && !e.Brand.Deleted))
                    && (e.TaxCategory == null ||
                        (e.TaxCategory != null && !e.TaxCategory.Hidden && !e.TaxCategory.Deleted))
                    && e.SectionProducts != null && e.SectionProducts.Any(d => d.SectionId == sId)
                );

            var ids = await productsQuery.Select(e => e.Id).Distinct().ToListAsync();
            return ids;
        }

        public async Task<bool> AddAsync(ProductVM model)
        {
            try
            {
                var reviewTips = await _reviewTipService.GetAllAsync();
                var tips = await _tipService.GetAllAsync();

                var result = _mapper.Map<Product>(model);

                var price = _mapper.Map<Price>(model.Price);
                var inventory = _mapper.Map<Inventory>(model.Inventory);
                var productSEO = _mapper.Map<ProductSEO>(model.ProductSEO);

                result.Price = price;
                result.Inventory = inventory;
                result.ProductSEO = productSEO;


                if (tips != null && tips.Any())
                {
                    result.ProductTips = tips.Select(e => new ProductTip
                    {
                        ArName = e.ArName,
                        EnName = e.EnName,
                        ArDescription = e.ArDescription,
                        EnDescription = e.EnDescription,
                        Picture = e.Picture,
                        Hidden = e.Hidden,
                        DisplayOrder = e.DisplayOrder,
                        ProductId = model.Id,
                        CreatedOnUtc = Extantion.AddUtcTime(),
                    }).ToList();
                }

                if (reviewTips != null && reviewTips.Any())
                {
                    result.ProductReviewTips = reviewTips.Select(e => new ProductReviewTip
                    {
                        ArName = e.ArName,
                        EnName = e.EnName,
                        ArDescription = e.ArDescription,
                        EnDescription = e.EnDescription,
                        Picture = e.Picture,
                        Hidden = e.Hidden,
                        DisplayOrder = e.DisplayOrder,
                        ProductId = model.Id,
                        CreatedOnUtc = Extantion.AddUtcTime(),
                    }).ToList();
                }

                await _writeDbContext.AddAsync(result);
                var saveResult = await _writeDbContext.SaveChangesAsync();

                //if (saveResult > 0)
                //{
                //    var info = await GetByIdAsync(result.Id);
                //    if (info != null)
                //    {
                //        var operationType = OperationType.AddProduct;
                //        info.OperationType = operationType;
                //        var message = JsonSerializer.Serialize(info);
                //        await _odooService.SendSQS(message, operationType);
                //    }
                //}


                return true;
            }
            catch (Exception ex)
            {
            }

            PushLog(Message(CommandResultType.CreationFailed));

            return false;
        }

        public async Task<bool> UpdateAsync(ProductVM model)
        {
            try
            {
                await DeleteOldCategoriesAndTags(model);

                var result = _mapper.Map<Product>(model);
                var price = _mapper.Map<Price>(model.Price);
                var inventory = _mapper.Map<Inventory>(model.Inventory);
                var productSEO = _mapper.Map<ProductSEO>(model.ProductSEO);

                result.Price = price;
                result.Inventory = inventory;
                result.ProductSEO = productSEO;

                _writeDbContext.Update(result);
                var saveResult = await _writeDbContext.SaveChangesAsync();

                //if (saveResult > 0)
                //{
                //    var info = await GetByIdAsync(result.Id);
                //    if (info != null)
                //    {
                //        var operationType = OperationType.EditProduct;
                //        info.ProductId = result.OdooProductId;
                //        info.OperationType = operationType;
                //        var message = JsonSerializer.Serialize(info);
                //        await _odooService.SendSQS(message, operationType);
                //    }
                //}


                return true;
            }
            catch (Exception ex)
            {
            }

            PushLog(Message(CommandResultType.UpdateFailed));
            return false;
        }

        private async Task DeleteOldCategoriesAndTags(ProductVM model)
        {
            var productCategories =
                await _UoW.ProductCategoryRepository.GetAsync(predicate: e => e.ProductId == model.Id);
            if (productCategories.Any())
                _UoW.ProductCategoryRepository.DeleteRange(productCategories);

            var productTas = await _UoW.ProductTagRepository.GetAsync(predicate: e => e.ProductId == model.Id);
            if (productTas.Any())
                _UoW.ProductTagRepository.DeleteRange(productTas);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var result = await _UoW.ProductRepository.GetByIdAsync(id);
                if (result != null)
                {
                    result.Deleted = true;
                    _UoW.ProductRepository.Update(result);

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

        public async Task<bool> AnyAsync(int id)
        {
            return await _UoW.ProductRepository.Any(e => e.Id == id && e.Hidden != true);
        }

        public async Task<ProductVM?> GetAsync(int id)
        {
            var product = await _UoW.ProductRepository.GetFirstProjectionAsync<ProductVM>(
                config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id);
            return product;
        }

        public async Task<JqueryDataTablesPagedResults<ProductViewModel>> GetDataTableAsync(
            JqueryDataTablesParameters table)
        {
            var q = table.Search.Value.ToLower();

            var result = await _UoW.ProductRepository.GetDataTableProjectionOrderedAsync<ProductViewModel>(
                query: query =>
                {
                    if (!string.IsNullOrWhiteSpace(q))
                    {
                        query = query.Where(e =>
                            (e.ArName != null && e.ArName.ToLower().Contains(q)) ||
                            (e.EnName != null && e.EnName.ToLower().Contains(q))
                        );
                    }


                    return query;
                },
                table: table,
                config: _mapper.ConfigurationProvider,
                orderBy: e =>
                    e.OrderBy(d => d.DisplayOrder).ThenByDescending(e => e.CreatedOnUtc).ThenByDescending(e => e.Id)
            );

            return result;
        }


        public async Task<IEnumerable<SelectListVM>> GetProductsSelectList(List<int> selectedProductIds, int? productId)
        {
            return await _UoW.ProductRepository
                .GetProjectionAsync<SelectListVM>(
                    config: _mapper.ConfigurationProvider,
                    language: "en",
                    predicate: e => !e.Hidden && !e.Deleted && !selectedProductIds.Contains(e.Id) && e.Id != productId
                );
        }


        public async Task<bool> UpdateLowestPriceAsync(int productId)
        {
            try
            {
                var combinations = await _UoW.ProductAttributeCombinationRepository.GetQuery()
                    .Where(c => c.ProductId == productId)
                    .Select(c => c.Price)
                    .ToListAsync();

                if (!combinations.Any())
                    return false;

                var lowestPrice = combinations.Min();

                var product = await _UoW.ProductRepository.GetQuery()
                    .FirstOrDefaultAsync(p => p.Id == productId);

                if (product == null)
                    return false;

                product.Price ??= new Price();
                product.Price.LowestProductAttributesCombinePrice = lowestPrice;

                _writeDbContext.Update(product);
                var saveResult = await _writeDbContext.SaveChangesAsync();

                return saveResult > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        #endregion


        #region Web

        #region Get Products

        public IQueryable<SectionProductLightVM>? GetProductsDtoAsync(string language, List<int>? catIds = null,
            int? setId = null, string? search = null, string? userId = null, List<string>? filterNames = null,
            int? tagId = null)
        {
            var productsQuery = _UoW.ProductRepository.GetQuery()
                .Where(e =>
                    (e.Published && !e.Deleted && !e.Hidden)
                    && (e.Brand == null || (e.Brand != null && !e.Brand.Hidden && !e.Brand.Deleted))
                    && (e.TaxCategory == null ||
                        (e.TaxCategory != null && !e.TaxCategory.Hidden && !e.TaxCategory.Deleted))
                );

            if (catIds != null && catIds.Any())
            {
                productsQuery = productsQuery
                    .Where(e => e.ProductCategories != null &&
                                e.ProductCategories.Any(e => catIds.Contains(e.CategoryId)));
            }
            else if (setId.HasValue && setId.Value > 0)
            {
                productsQuery = productsQuery
                    .Where(e => e.SectionProducts != null && e.SectionProducts.Any(sp => sp.SectionId == setId.Value));
            }
            else if (tagId != null && tagId.HasValue && tagId.Value > 0)
            {
                productsQuery = productsQuery
                    .Where(e => e.ProductTags != null && e.ProductTags.Any(sp => sp.TagId == tagId.Value));
            }

            if (filterNames != null && filterNames.Any())
            {
                foreach (var filterName in filterNames)
                {
                    if (language == "ar")
                    {
                        productsQuery = productsQuery.Where(p =>
                            p.ProductAttributeMappings.Any(pam =>
                                pam.AttributeValues.Any(pav => pav.ArName == filterName)));
                    }
                    else
                    {
                        productsQuery = productsQuery.Where(p =>
                            p.ProductAttributeMappings.Any(pam =>
                                pam.AttributeValues.Any(pav => pav.EnName == filterName)));
                    }
                }
            }


            if (!string.IsNullOrEmpty(search))
            {
                string lowerCaseSearch = search.ToLower();

                productsQuery = productsQuery.Where(e =>
                    e.EnName.ToLower().Contains(lowerCaseSearch) || e.ArName.ToLower().Contains(lowerCaseSearch));
            }

            var productsList = productsQuery
                .OrderBy(e => e.DisplayOrder)
                .ThenByDescending(e => e.Id)
                .ProjectTo<SectionProductLightVM>(_mapper.ConfigurationProvider, new { language, userId });


            return productsList;
        }

        #endregion


        #region Get Product Details

        public async Task<ProductDetailsLightVM?> GetProductDetailsAsync(int id, string language, string? userId = null)
        {
            ProductDetailsLightVM? productDetails = await FetchProductDetails(id, language, userId);
            if (productDetails == null)
                return null;

            productDetails.ProductAttributeMappings = await GetProductAttributeMappings(productDetails.Id, language);
            List<int>? categoryIds = await FetchCategoryIds(id);
            productDetails.ProductCategories = await RelatedCategoryProductsAsync(id, language, categoryIds, userId);
            productDetails.ReviewsCount = await CountReviews(id);

            return productDetails;
        }


        private async Task<ICollection<ProductAttributeMappingDto>?> GetProductAttributeMappings(int productId,
            string language)
        {
            var key = $"product_attribute_mappings_{productId}_{language}";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<ICollection<ProductAttributeMappingDto>>(key);

            // otherwise load from DB...
            var product = _UoW.ProductRepository.GetQuery()
                .Include(p => p.ProductAttributeCombinations)
                .ThenInclude(p => p.CombinationValues)
                .ThenInclude(p => p.ProductAttributeValue)
                .ThenInclude(p => p.ProductAttributeMapping)
                .ThenInclude(p => p.ProductAttribute)
                .FirstOrDefault(p => p.Id == productId);

            if (product?.ProductAttributeCombinations == null)
                return new List<ProductAttributeMappingDto>();

            var lowestPriceCombination = product.ProductAttributeCombinations
                .Where(pc => pc.Published)
                .OrderBy(pc => pc.Price)
                .FirstOrDefault();

            var allValues = product.ProductAttributeCombinations
                .Where(pc => pc.Published)
                .SelectMany(pc => pc.CombinationValues)
                .Select(cv => cv.ProductAttributeValue)
                .Where(v => v != null)
                .Distinct()
                .ToList();

            var mappingDtos = allValues
                .GroupBy(v => v.ProductAttributeMappingId)
                .Select(g =>
                {
                    var firstVal = g.FirstOrDefault();
                    if (firstVal == null || firstVal.ProductAttributeMapping == null)
                        return null;
                    var mappingEntity = firstVal.ProductAttributeMapping;
                    return new ProductAttributeMappingDto
                    {
                        Id = mappingEntity.Id,
                        Name = language == "ar"
                            ? mappingEntity.ProductAttribute?.ArName
                            : mappingEntity.ProductAttribute?.EnName,
                        AttributeType = mappingEntity.AttributeType,
                        AttributeValues = g.Select(x => new ProductAttributeValueDto
                        {
                            Id = x.Id,
                            Name = language == "ar" ? x.ArName : x.EnName,
                            Picture = x.Picture,
                            Color = x.Color,
                            Price = x.Price,
                            IsPreSelected = lowestPriceCombination?.CombinationValues
                                .Any(cv => cv.ProductAttributeValueId == x.Id) == true,
                        }).ToList()
                    };
                })
                .Where(dto => dto != null)
                .ToList()!;


            // then cache it for 0 minutes
            if (mappingDtos.Any())
            {
                await _cache.SetAsync(key, mappingDtos, Config.AbsoluteExpirationMinute);
            }

            return mappingDtos;
        }

        private async Task<ProductDetailsLightVM?> FetchProductDetails(int id, string language, string? userId)
        {
            var key = $"product_details_{id}_{language}";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<ProductDetailsLightVM>(key);

            // otherwise load from DB...
            var productDetails = await _UoW.ProductRepository.GetQuery()
                .Where(e => e.Id == id && !e.Hidden && e.Published)
                .ProjectTo<ProductDetailsLightVM>(_mapper.ConfigurationProvider, new { language, userId })
                .FirstOrDefaultAsync();

            // then cache it for 0 minutes
            await _cache.SetAsync(key, productDetails, Config.AbsoluteExpirationMinute);

            if (userId != null && productDetails is { RelatedProduct: not null } &&
                productDetails.RelatedProduct.Count != 0)
            {
                var productIds = productDetails.RelatedProduct.Select(e => e.Id);
                var userFaves = await _UoW.UserFavoriteRepository.GetQuery()
                    .Where(f => productIds.Contains(f.ProductId) && f.UserId == userId)
                    .AsNoTracking()
                    .ToListAsync();
                foreach (var product in productDetails.RelatedProduct)
                {
                    product.IsFavorite = userFaves.Any(f => f.ProductId == product.Id && f.UserId == userId);
                }
            }

            return productDetails;
        }

        private async Task<List<int>?> FetchCategoryIds(int id)
        {
            var key = $"product_categoryIds_{id}";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<List<int>>(key);

            // otherwise load from DB...
            var data = await _UoW.ProductCategoryRepository.GetQuery()
                .Where(e => e.ProductId == id && !e.Deleted && !e.Hidden)
                .Select(e => e.CategoryId)
                .ToListAsync();


            // then cache it for 0 minutes
            await _cache.SetAsync(key, data, Config.AbsoluteExpirationMinute);
            return data;
        }

        private async Task<ICollection<SectionProductLightVM>?> RelatedCategoryProductsAsync(int id, string language,
            List<int>? categoryIds, string? userId)
        {
            if (categoryIds != null)
            {
                var key = $"related_category_products_{id}_{language}_{string.Join("_", categoryIds)}";
                if (await _cache.ExistsAsync(key))
                    return await _cache.GetAsync<ICollection<SectionProductLightVM>>(key);

                // otherwise load from DB...
                var relatedCategoryProducts = await _UoW.ProductRepository.GetQuery().Where(e =>
                        e.ProductCategories.Any(c => categoryIds.Contains(c.CategoryId)) && e.Id != id &&
                        e.Published)
                    .OrderBy(e => e.DisplayOrder)
                    .ThenByDescending(e => e.Id)
                    .Take(15)
                    .ProjectTo<SectionProductLightVM>(_mapper.ConfigurationProvider, language)
                    .ToListAsync();


                // then cache it for 0 minutes
                await _cache.SetAsync(key, relatedCategoryProducts, Config.AbsoluteExpirationMinute);
                //get favorite for those products

                if (userId == null) return relatedCategoryProducts;

                var productIds = relatedCategoryProducts.Select(e => e.Id);
                var userFaves = await _UoW.UserFavoriteRepository.GetQuery()
                    .Where(f => productIds.Contains(f.ProductId) && f.UserId == userId)
                    .AsNoTracking()
                    .ToListAsync();
                foreach (var product in relatedCategoryProducts)
                {
                    product.IsFavorite = userFaves.Any(f => f.ProductId == product.Id && f.UserId == userId);
                }

                return relatedCategoryProducts;
            }


            return null;
        }


        private async Task<int> CountReviews(int productId)
        {
            var key = $"product_reviews_count_{productId}";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<int>(key);

            // otherwise load from DB...
            var data = await _UoW.ProductReviewRepository.CountAsync(pr => pr.ProductId == productId && pr.IsApproved);

            // then cache it for 0 minutes
            await _cache.SetAsync(key, data, Config.AbsoluteExpirationMinute);
            return data;
        }

        #endregion


        #region Attrinutes

        public async Task<List<ProductAttributeMappingDto>> GetProductAttributesAsync(List<int> productIds,
            string language = "en")
        {
            var productAttributes = await _UoW.ProductRepository.GetQuery()
                .Where(p => productIds.Contains(p.Id) && !p.Hidden && !p.Deleted)
                .SelectMany(p => p.ProductAttributeMappings.Where(e => !e.Deleted && !e.Hidden && e.IncludeInFilter))
                .Include(pa => pa.ProductAttribute)
                .Include(pa => pa.AttributeValues)
                .ProjectTo<ProductAttributeMappingDto>(_mapper.ConfigurationProvider, new { language })
                .ToListAsync();

            var groupedAttributes = productAttributes
                .GroupBy(pa => pa.Id)
                .Select(group =>
                {
                    var firstAttribute = group.First();

                    firstAttribute.AttributeValues = group
                        .SelectMany(pa => pa.AttributeValues)
                        .GroupBy(av => language == "ar" ? av.Name : av.Name)
                        .Select(g => g.OrderBy(av => av.DisplayOrder).First())
                        .OrderBy(av => av.DisplayOrder)
                        .ToList();

                    return firstAttribute;
                })
                .ToList();

            return groupedAttributes;
        }

        public async Task<List<ProductAttributeFilterMappingDto>?> GetProductAttributesFilterAsync(int? catId,
            int? secId)
        {
            // add cache here.

            var key = $"product_attributes_cat_{catId}_sec_{secId}";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<List<ProductAttributeFilterMappingDto>>(key);

            string? filterData = null;

            // Get FilterData from Category if catId is not null
            if (catId.HasValue)
            {
                var category = await _UoW.CategoryRepository.GetFirstAsync(e => e.Id == catId.Value);
                filterData = category?.FilterData;
            }

            // Get FilterData from Section if secId is provided and catId is null
            if (filterData == null && secId.HasValue)
            {
                var section = await _UoW.SectionRepository.GetFirstAsync(e => e.Id == secId.Value);
                filterData = section?.FilterData;
            }

            if (!catId.HasValue && !secId.HasValue)
            {
                filterData = await _configurationService.GetConfigSearchForAllCategories();
            }

            // If no FilterData is available, return an empty list
            if (string.IsNullOrWhiteSpace(filterData)) return new List<ProductAttributeFilterMappingDto>();

            try
            {
                var filterMappings =
                    JsonConvert.DeserializeObject<List<ProductAttributeFilterMappingDto>>(filterData) ??
                    new List<ProductAttributeFilterMappingDto>();
                await _cache.SetAsync(key, filterMappings, Config.AbsoluteExpirationMinute);
                return filterMappings;
            }
            catch (JsonException ex)
            {
                PushLog($"Failed to deserialize FilterData: {ex.Message}");
                return new List<ProductAttributeFilterMappingDto>();
            }
        }


        public async Task<List<ProductAttributeFilterMappingDto>> GetProductAttributesFilterAsync(List<int> productIds,
            string language = "en")
        {
            // Query with projection using AutoMapper's ProjectTo
            var productAttributes = await _UoW.ProductRepository.GetQuery()
                .Where(p => productIds.Contains(p.Id) && !p.Hidden && !p.Deleted)
                .SelectMany(p => p.ProductAttributeMappings.Where(e => !e.Deleted && !e.Hidden && e.IncludeInFilter))
                .Include(pa => pa.ProductAttribute)
                .Include(pa => pa.AttributeValues)
                .ProjectTo<ProductAttributeFilterMappingDto>(_mapper.ConfigurationProvider, new { language })
                .ToListAsync();

            // Group by ProductAttributeId to avoid duplication
            var groupedAttributes = productAttributes
                .GroupBy(pa => pa.Id)
                .Select(group =>
                {
                    // Take the first attribute for mapping base properties
                    var firstAttribute = group.First();

                    // Combine and deduplicate attribute values
                    firstAttribute.AttributeValues = group
                        .SelectMany(pa => pa.AttributeValues)
                        .GroupBy(av => language == "ar" ? av.Name : av.Name)
                        .Select(g => g.OrderBy(av => av.DisplayOrder).First())
                        .OrderBy(av => av.DisplayOrder)
                        .ToList();

                    return firstAttribute;
                })
                .ToList();

            return groupedAttributes;
        }


        public async Task<(decimal price, string availability)> CalculateProductPriceAsync(int productId,
            List<int>? selectedAttributeValueIds = null)
        {
            var key =
                $"calculate_product_price_{productId}_{(selectedAttributeValueIds != null && selectedAttributeValueIds.Any() ? string.Join(',', selectedAttributeValueIds) : null)}";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<(decimal price, string availability)>(key);

            // otherwise load from DB...
            Product? product = await GetProductWithAttributesAndCombinationsAsync(productId);

            if (product == null)
                return (0, "Not Available");

            decimal totalPrice = product.Price.ProductPrice.Value;
            string availabilityMessage = "Available";

            if (product.ProductAttributeCombinations != null && product.ProductAttributeCombinations.Any())
            {
                var combos = product.ProductAttributeCombinations
                    .Where(c => c.Published)
                    .ToList();

                var selectedSorted = selectedAttributeValueIds
                    .OrderBy(i => i)
                    .ToList();

                var matching = combos.FirstOrDefault(c =>
                {
                    var ids = c.CombinationValues
                        .Select(cv => cv.ProductAttributeValueId)
                        .OrderBy(i => i)
                        .ToList();

                    return ids.SequenceEqual(selectedSorted);
                });
                if (matching != null)
                {
                    totalPrice = matching.Price;

                    var isAvailableInWarehouse = await _UoW.WarehouseStockRepository.GetQuery()
                        .AnyAsync(ws => ws.ProductId == productId &&
                                        ws.ProductAttributeCombinationId == matching.Id &&
                                        ws.AvailableQuantity > 0);

                    if (!isAvailableInWarehouse)
                    {
                        availabilityMessage = "Not Available";
                    }
                }
                else
                {
                    availabilityMessage = "Not Available";
                }
            }
            else
            {
                var isAvailableInWarehouse = await _UoW.WarehouseStockRepository.GetQuery()
                    .AnyAsync(ws => ws.ProductId == productId && ws.AvailableQuantity > 0);

                if (!isAvailableInWarehouse)
                {
                    availabilityMessage = "Not Available";
                }
            }

            var result = (totalPrice, availabilityMessage);
            // then cache it for 0 minutes
            await _cache.SetAsync(key, result, Config.AbsoluteExpirationMinute);
            return result;
        }

        private async Task<Product?> GetProductWithAttributesAndCombinationsAsync(int productId)
        {
            return await _UoW.ProductRepository.GetQuery()
                .Where(e => !e.Deleted && !e.Hidden && e.Published)
                .Include(p => p.ProductAttributeMappings.Where(e => !e.Deleted && !e.Hidden))
                .ThenInclude(e => e.AttributeValues.Where(e => !e.Deleted && !e.Hidden))
                .Include(p => p.ProductAttributeCombinations.Where(e => e.Published))
                .ThenInclude(pc => pc.CombinationValues)
                .FirstOrDefaultAsync(p => p.Id == productId);
        }

        #endregion

        #endregion


        #region Odoo

        public async Task<OdooProduct?> GetByIdAsync(int id)
        {
            return await _UoW.ProductRepository.GetQuery().Where(e => e.Id == id && !e.Deleted)
                .ProjectTo<OdooProduct>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        #endregion
    }
}