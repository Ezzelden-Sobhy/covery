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
    public class ProductAttributeService : ServiceBase<ProductAttribute> , IProductAttributeService
    {
        private readonly IMapper _mapper;
        private readonly IProductAttributeMappingService  _productAttributeMappingService;
        private readonly UnitOfWork _UoW;
        private readonly ReadDBContext _db;
        public ProductAttributeService(IMapper mapper, UnitOfWork uoW, ReadDBContext db, IProductAttributeMappingService productAttributeMappingService)
        {
            _mapper = mapper;
            _UoW = uoW;
            _db = db;
            _productAttributeMappingService = productAttributeMappingService;
        }

        #region Dashboard

        public async Task<IEnumerable<ProductAttributeVM>?> GetAllAsync()
        {
            return await _UoW.ProductAttributeRepository.GetProjectionAsync<ProductAttributeVM>(config: _mapper.ConfigurationProvider,
                 orderBy: e => e.OrderByDescending(e => e.DisplayOrder).ThenByDescending(e => e.Id));
        }
        public async Task<ProductAttributeVM?> GetAsync(int id)
        {
            return await _UoW.ProductAttributeRepository.GetFirstProjectionAsync<ProductAttributeVM>(config: _mapper.ConfigurationProvider, predicate: e => e.Id == id);
        }
        public async Task<bool> AddAsync(ProductAttributeVM model)
        {
            try
            { 
                var result = _mapper.Map<ProductAttribute>(model);
                await _UoW.ProductAttributeRepository.AddAsync(result);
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
        public async Task<bool> UpdateAsync(ProductAttributeVM model)
        {

            try
            {
                var result = _mapper.Map<ProductAttribute>(model);
                _UoW.ProductAttributeRepository.Update(result);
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
                var result = await _UoW.ProductAttributeRepository.GetByIdAsync(id);
                if (result != null)
                {

                    result.Deleted = true;
                    _UoW.ProductAttributeRepository.Update(result);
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
            return await _UoW.ProductAttributeRepository.Any(e =>e.Id == id  );
        }

        public async Task<SelectList> GetSelectListAsync(int productId, int? selectedId = null)
        {
            //var assignedAttributeIds = await _productAttributeMappingService.AssignedAttributeIds(productId); && !assignedAttributeIds.Contains(e.Id)

            var availableAttributes = await _UoW.ProductAttributeRepository
                .GetProjectionAsync<SelectListVM>(config: _mapper.ConfigurationProvider, language: "en",
                    predicate: e => !e.Hidden && !e.Deleted );

            return new SelectList(availableAttributes, "Id", "Name", selectedId);
        }

        #endregion







    }
}