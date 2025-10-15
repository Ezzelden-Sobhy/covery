using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Category;
using Data.UnitOfWork;
using Domain.Models.Category;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Application.ViewModels.Invoices;
using System.Linq.Expressions;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Infrastructure;
using Data.Context;
using AutoMapper.QueryableExtensions;
using Domain.Models.ProductAttributes;
using Application.ViewModels.Attributes;

namespace Application.Service.Implementation
{
    public class ProductAttributeValueService : ServiceBase<ProductAttributeValue> , IProductAttributeValueService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly ReadDBContext _db;
        public ProductAttributeValueService(IMapper mapper, UnitOfWork uoW, ReadDBContext db)
        {
            _mapper = mapper;
            _UoW = uoW;
            _db = db;
        }

        #region Dashboard

        public async Task<IEnumerable<ProductAttributeValueVM>?> GetAllAsync(int productAttributeMappingId)
        {
            return await _UoW.ProductAttributeValueRepository.GetProjectionAsync<ProductAttributeValueVM>(config: _mapper.ConfigurationProvider,
               predicate: e=>e.ProductAttributeMappingId == productAttributeMappingId, orderBy: e => e.OrderByDescending(e => e.DisplayOrder).ThenByDescending(e => e.Id));
        }

        public async Task<ProductAttributeValueVM?> GetAsync(int id)
        {
            return await _UoW.ProductAttributeValueRepository.GetFirstProjectionAsync<ProductAttributeValueVM>(config: _mapper.ConfigurationProvider, predicate: e => e.Id == id);
        }
        public async Task<bool> AddAsync(ProductAttributeValueVM model)
        {
            try
            { 
                var result = _mapper.Map<ProductAttributeValue>(model);

                if (model.IsPreSelected)
                {
                    var existingValues = await _UoW.ProductAttributeValueRepository.GetAsync( predicate: p => p.ProductAttributeMappingId == model.ProductAttributeMappingId && p.IsPreSelected);
                    foreach (var value in existingValues)
                    {
                        value.IsPreSelected = false;
                        _UoW.ProductAttributeValueRepository.Update(value);
                    }
                }


                await _UoW.ProductAttributeValueRepository.AddAsync(result);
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
        public async Task<bool> UpdateAsync(ProductAttributeValueVM model)
        {

            try
            {
                var result = _mapper.Map<ProductAttributeValue>(model);

                if (model.IsPreSelected)
                {
                    var existingValues = await _UoW.ProductAttributeValueRepository.GetAsync(predicate: p => p.ProductAttributeMappingId == model.ProductAttributeMappingId && p.IsPreSelected && p.Id != model.Id);
                    foreach (var value in existingValues)
                    {
                        value.IsPreSelected = false;
                        _UoW.ProductAttributeValueRepository.Update(value);
                        await _UoW.SaveChangesAsync(isTransaction: false);

                    }
                }

                _UoW.ProductAttributeValueRepository.Update(result);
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
                var result = await _UoW.ProductAttributeValueRepository.GetByIdAsync(id);
                if (result != null)
                {

                    result.Deleted = true;
                    _UoW.ProductAttributeValueRepository.Update(result);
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
            return await _UoW.ProductAttributeValueRepository.Any(e =>e.Id == id  );
        }

        #endregion



        public async Task<IEnumerable<ProductAttributeValue>> GetByIdsAsync(IEnumerable<int> ids)
        {
            var result= await _UoW.ProductAttributeValueRepository.GetQuery().Where( e => ids.Contains(e.Id))
                .Include(e=>e.ProductAttributeMapping)
                .ThenInclude(e=>e.ProductAttribute)
                .OrderBy(e=>e.DisplayOrder)
                .ThenByDescending(e=>e.Id)
                .ToListAsync();
            return result;
        }

        public async Task<IEnumerable<ProductAttributeValue>> GetValuesByMappingIdAsync(int mappingId)
        {
            return await _UoW.ProductAttributeValueRepository
                                    .GetQuery()
                                    .Where(x => x.ProductAttributeMappingId == mappingId)
                                    .ToListAsync();
        }

    }
}