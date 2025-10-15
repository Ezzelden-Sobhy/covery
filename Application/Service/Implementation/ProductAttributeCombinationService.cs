using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Attributes;
using Application.ViewModels.Block;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.AttributeCombination;
using Domain.Models.Constants;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Service.Implementation
{
    public class ProductAttributeCombinationService : ServiceBase<ProductAttributeCombination>, IProductAttributeCombinationService
    {
        private readonly UnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;
        private readonly IProductAttributeValueService  _productAttributeValueService;
        private readonly IProductAttributeMappingService _productAttributeMappingService;
        private readonly IProductService  _productService;

        public ProductAttributeCombinationService(IMapper mapper, IMemoryCache cache, UnitOfWork unitOfWork, IProductAttributeValueService productAttributeValueService, IProductAttributeMappingService productAttributeMappingService, IProductService productService)
        {
            _mapper = mapper;
            _cache = cache;
            _unitOfWork = unitOfWork;
            _productAttributeValueService = productAttributeValueService;
            _productAttributeMappingService = productAttributeMappingService;
            _productService = productService;
        }


        #region CRUD
        public async Task<IEnumerable<ProductAttributeCombinationViewModel>?> GetAllAsync(int productId)
        {
            var result = await _unitOfWork.ProductAttributeCombinationRepository
                .GetQuery()
                .Where(e => e.ProductId == productId && !e.Deleted)
                .Include(e => e.CombinationValues)
                .ThenInclude(cv => cv.ProductAttributeValue)
                .ProjectTo<ProductAttributeCombinationViewModel>(_mapper.ConfigurationProvider  )
                .ToListAsync();

            return result;
        }

        public async Task<bool> AddAsync(ProductAttributeCombinationViewModel model)
        {
            var combination = new ProductAttributeCombination
            {
                ProductId = model.ProductId,
                Price = model.Price,
                Published = model.Published,
                CombinationValuesNames = model.CombinationValuesNames 
            };

            var selectedAttributeValues = await _productAttributeValueService.GetByIdsAsync(model.SelectedAttributeValueIds);

            combination.CombinationValuesNames = string.Join(", ", selectedAttributeValues.Select(av => $"{av.ProductAttributeMapping.ProductAttribute.EnName}: {av.EnName}"));



            combination.CombinationValues = model.SelectedAttributeValueIds.Select(valueId => new ProductAttributeCombinationValue
            {
                ProductAttributeValueId = valueId
            }).ToList();

            await _unitOfWork.ProductAttributeCombinationRepository.AddAsync(combination);

            if (await _unitOfWork.SaveChangesAsync(isTransaction: false) > 0)
            {

                await _productService.UpdateLowestPriceAsync(model.ProductId);
                PushLog(Message(CommandResultType.CreationSuccess));
                return true;
            }

            PushLog(Message(CommandResultType.CreationFailed));
            return false;

        }

        public async Task<ProductAttributeCombinationViewModel?> GetByIdAsync(int id)
        {
            var combination = await _unitOfWork.ProductAttributeCombinationRepository
                .GetQuery()
                .Include(e => e.CombinationValues)
                    .ThenInclude(cv => cv.ProductAttributeValue)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (combination == null)
            {
                return null;
            }

            var model = _mapper.Map<ProductAttributeCombinationViewModel>(combination);
            return model;
        }

        public async Task<bool> UpdateAsync(ProductAttributeCombinationViewModel model)
        {
            var combination = await _unitOfWork.ProductAttributeCombinationRepository.GetQuery().Include(e => e.CombinationValues).FirstOrDefaultAsync(e => e.Id == model.Id);

            _mapper.Map(model, combination);


            _unitOfWork.ProductAttributeCombinationValueRepository.DeleteRange(combination.CombinationValues);

            var selectedAttributeValues = await _productAttributeValueService.GetByIdsAsync(model.SelectedAttributeValueIds);

            combination.CombinationValuesNames = string.Join(", ", selectedAttributeValues.Select(av => $"{av.ProductAttributeMapping.ProductAttribute.EnName}: {av.EnName}"));

            combination.CombinationValues = model.SelectedAttributeValueIds.Select(valueId => new ProductAttributeCombinationValue
            {
                ProductAttributeCombinationId = combination.Id,
                ProductAttributeValueId = valueId,
                
            }).ToList();

            _unitOfWork.ProductAttributeCombinationRepository.Update(combination);

            if (await _unitOfWork.SaveChangesAsync(isTransaction: false) > 0)
            {
                await _productService.UpdateLowestPriceAsync(model.ProductId);

                PushLog(Message(CommandResultType.UpdateSuccess));
                return true;
            }

            PushLog(Message(CommandResultType.UpdateFailed));
            return false;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var combination = await _unitOfWork.ProductAttributeCombinationRepository.GetByIdAsync(id);

            if (combination == null)
            {
                PushLog(Message(CommandResultType.DeleteFailed));
                return false;
            }


            combination.Deleted = true;

             _unitOfWork.ProductAttributeCombinationRepository.Update(combination);

            if (await _unitOfWork.SaveChangesAsync(isTransaction: false) > 0)
            {
                await _productService.UpdateLowestPriceAsync(combination.ProductId);

                PushLog(Message(CommandResultType.DeleteSuccess));
                return true;
            }

            PushLog(Message(CommandResultType.DeleteFailed));
            return false;
        }

        public async Task<bool> CombinationExistsAsync(int productId, List<int> selectedAttributeValueIds, int? excludeCombinationId = null)
        {
            var combinations = await _unitOfWork.ProductAttributeCombinationRepository
                .GetQuery()
                .Where(c => c.ProductId == productId)
                .Include(c => c.CombinationValues)
                .ToListAsync();

            foreach (var combination in combinations)
            {
                if (excludeCombinationId.HasValue && combination.Id == excludeCombinationId.Value)
                    continue;

                var combinationValueIds = combination.CombinationValues
                    .Select(e => e.ProductAttributeValueId)
                    .OrderBy(id => id)
                    .ToList();

                if (combinationValueIds.SequenceEqual(selectedAttributeValueIds.OrderBy(id => id)))
                {
                    return true;
                }
            }

            return false;
        }

        #endregion


        #region Generate All Combinations

        public async Task<int> GenerateAllCombinationsAsync(int productId)
        {
            var attributeMappings = await _productAttributeMappingService.GetByProductIdAsync(productId);
            if (attributeMappings == null || !attributeMappings.Any())
                return 0; 


            var allValueSets = new List<List<int>>();

            foreach (var mapping in attributeMappings)
            {
                var values = await _productAttributeValueService.GetValuesByMappingIdAsync(mapping.Id);
                allValueSets.Add(values.Select(v => v.Id).ToList());
            }

            var allCombinations = GenerateCartesianProduct(allValueSets);

            int createdCount = 0;
            foreach (var combinationValueIds in allCombinations)
            {
                if (!await CombinationExistsAsync(productId, combinationValueIds))
                {
                    var newCombination = new ProductAttributeCombination
                    {
                        ProductId = productId,
                        Price = 0,
                        Published = false,
                    };

                    var selectedAttributeValues = await _productAttributeValueService.GetByIdsAsync(combinationValueIds);

                    newCombination.CombinationValuesNames = string.Join(", ", selectedAttributeValues.Select(av =>
                        $"{av.ProductAttributeMapping.ProductAttribute.EnName}: {av.EnName}"
                    ));

                    newCombination.CombinationValues = combinationValueIds.Select(valueId =>
                        new ProductAttributeCombinationValue
                        {
                            ProductAttributeValueId = valueId
                        }).ToList();

 

                    await _unitOfWork.ProductAttributeCombinationRepository.AddAsync(newCombination);
                    createdCount++;
                }
            }

            if (await _unitOfWork.SaveChangesAsync(isTransaction: false) > 0)
            {
                PushLog(Message(CommandResultType.UpdateSuccess));
            }

            return createdCount;
        }

        private async Task<bool> CombinationExistsAsync(int productId, List<int> selectedAttributeValueIds)
        {
            var existingCombinations = await _unitOfWork.ProductAttributeCombinationRepository.GetQuery()
                .Where(c => c.ProductId == productId )
                .Include(c => c.CombinationValues)
                .ToListAsync();

            foreach (var combo in existingCombinations)
            {
                var comboValueIds = combo.CombinationValues
                    .Select(cv => cv.ProductAttributeValueId)
                    .OrderBy(id => id)
                    .ToList();

                if (comboValueIds.SequenceEqual(selectedAttributeValueIds.OrderBy(id => id)))
                {
                    return true; 
                }
            }
            return false;
        }

        private List<List<int>> GenerateCartesianProduct(List<List<int>> lists)
        {
            if (lists == null || lists.Count == 0 || lists.Any(l => l.Count == 0))
                return new List<List<int>>();

            var result = new List<List<int>> { new List<int>() };

            foreach (var list in lists)
            {
                var temp = new List<List<int>>();
                foreach (var combination in result)
                {
                    foreach (var item in list)
                    {
                        var newCombo = new List<int>(combination) { item };
                        temp.Add(newCombo);
                    }
                }
                result = temp;
            }

            return result;
        }

        #endregion



    }
}