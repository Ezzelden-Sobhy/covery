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

namespace Application.Service.Implementation
{
    public class TaxCategoryService : ServiceBase<Category>, ITaxCategoryService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly ReadDBContext _db;
        public TaxCategoryService(IMapper mapper, UnitOfWork uoW, ReadDBContext db)
        {
            _mapper = mapper;
            _UoW = uoW;
            _db = db;
        }

        #region Dashboard

        public async Task<IEnumerable<TaxCategoryVM>?> GetAllAsync()
        {
            return await _UoW.TaxCategoryRepository.GetProjectionAsync<TaxCategoryVM>(config: _mapper.ConfigurationProvider,
                predicate: e => !e.Deleted, orderBy: e => e.OrderByDescending(e => e.DisplayOrder).ThenByDescending(e => e.Id));
        }

        public async Task<TaxCategoryVM?> GetAsync(int id)
        {
            return await _UoW.TaxCategoryRepository.GetFirstProjectionAsync<TaxCategoryVM>(config: _mapper.ConfigurationProvider, predicate: e => e.Id == id);
        }
        public async Task<bool> AddAsync(TaxCategoryVM model)
        {
            try
            { 
                var Category = _mapper.Map<TaxCategory>(model);
                await _UoW.TaxCategoryRepository.AddAsync(Category);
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
        public async Task<bool> UpdateAsync(TaxCategoryVM model)
        {

            try
            {
                var taxCategory = _mapper.Map<TaxCategory>(model);
                _UoW.TaxCategoryRepository.Update(taxCategory);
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
                var result = await _UoW.TaxCategoryRepository.GetByIdAsync(id);
                if (result != null)
                {

                    result.Deleted = true;
                    _UoW.TaxCategoryRepository.Update(result);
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
            return await _UoW.TaxCategoryRepository.Any(e =>e.Id == id  );
        }
        public async Task<SelectList> GetTaxCategorySelectListAsync(int? selectedId = null)
        {
            var getCategorys = await _UoW.TaxCategoryRepository
                .GetProjectionAsync<SelectListVM>(config: _mapper.ConfigurationProvider,language: "en",
                predicate: e => !e.Hidden && !e.Deleted, orderBy: e => e.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id));
            return new SelectList(getCategorys, "Id", "Name", selectedId);
        }

        #endregion







    }
}