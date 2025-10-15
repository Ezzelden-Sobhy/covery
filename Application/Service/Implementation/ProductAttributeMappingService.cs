using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Data.UnitOfWork;
using Data.Context;
using AutoMapper.QueryableExtensions;
using Domain.Models;
using Application.ViewModels.Product;
using Domain.Models.ProductAttributes;
using Application.ViewModels.Attributes;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class ProductAttributeMappingService : ServiceBase<ProductAttributeMapping> , IProductAttributeMappingService
    {
        private readonly IMapper _mapper;
        private readonly IPredefinedProductAttributeValueService  _predefinedProductAttributeValueService;
        private readonly UnitOfWork _UoW;
        public ProductAttributeMappingService(IMapper mapper, UnitOfWork uoW, IPredefinedProductAttributeValueService predefinedProductAttributeValueService)
        {
            _mapper = mapper;
            _UoW = uoW;
            _predefinedProductAttributeValueService = predefinedProductAttributeValueService;
        }

        #region Dashboard
        public async Task<IEnumerable<ProductAttributeMappingVM>?> GetAllAsync(int productId)
        {
            var result =  await _UoW.ProductAttributeMappingRepository.GetProjectionAsync<ProductAttributeMappingVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.ProductId == productId, orderBy: e => e.OrderByDescending(e => e.DisplayOrder).ThenByDescending(e => e.Id));

            return result;
        }
        public async Task<ProductAttributeMappingVM?> GetAsync(int id)
        {
            return await _UoW.ProductAttributeMappingRepository.GetFirstProjectionAsync<ProductAttributeMappingVM>(config: _mapper.ConfigurationProvider, predicate: e => e.Id == id);
        }
        public async Task<bool> AddAsync(ProductAttributeMappingVM model)
        {
            try
            { 
                var result = _mapper.Map<ProductAttributeMapping>(model);

                var attributeValues = await _predefinedProductAttributeValueService.GetAllAsync(result.ProductAttributeId);

                if (attributeValues != null && attributeValues.Any())
                {
                    result.AttributeValues = attributeValues.Select(e => new ProductAttributeValue
                    {
                        ArName = e.ArName,
                        EnName = e.EnName,
                        IsPreSelected = e.IsPreSelected,
                        Price = e.Price,
                        UsePercentage = e.UsePercentage,
                        Hidden = e.Hidden,
                        DisplayOrder = e.DisplayOrder,
                        ProductAttributeMappingId = model.Id,
                        OdooProductAttributeOdooValueId = e.OdooProductAttributeOdooValueId,
                        CreatedOnUtc = Extantion.AddUtcTime(),
                    }).ToList();
                }

                result.IncludeInFilter = true;
                await _UoW.ProductAttributeMappingRepository.AddAsync(result);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.CreationSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.CreationFailed));

            return false;

        }


        public async Task<AttributeType?> GetAttributeTypeAsync(int ProductAttributeMappingId)
        {
            return await _UoW.ProductAttributeMappingRepository.GetQuery()
                .Where(e => e.Id == ProductAttributeMappingId).Select(e=>e.AttributeType)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateAsync(ProductAttributeMappingVM model)
        {

            try
            {
                var result = _mapper.Map<ProductAttributeMapping>(model);
                _UoW.ProductAttributeMappingRepository.Update(result);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.UpdateFailed));

            return false;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var result = await _UoW.ProductAttributeMappingRepository.GetByIdAsync(id);
                if (result != null)
                {

                    result.Deleted = true;
                    _UoW.ProductAttributeMappingRepository.Update(result);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        PushLog(Message(CommandResultType.DeleteSuccess));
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
            return await _UoW.ProductAttributeMappingRepository.Any(e =>e.Id == id  );
        }

        public async Task<IEnumerable<int>> AssignedAttributeIds(int productId)
        {
            var assignedAttributeIds = await _UoW.ProductAttributeMappingRepository
               .GetQuery().Where(e => e.ProductId == productId && !e.Deleted && !e.Hidden).Select(e => e.ProductAttributeId).ToListAsync();

            return assignedAttributeIds;
        }
        #endregion



        #region Combination

        public async Task<ICollection<ProductAttributeMapping>> GetByProductIdAsync(int productId)
        {
            var mappings = await _UoW.ProductAttributeMappingRepository
                .GetQuery()
                .Include(e => e.ProductAttribute)
                .Include(e => e.AttributeValues)
                .Where(e => e.ProductId == productId)
                .ToListAsync();

            return mappings;
        }

        #endregion



    }
}