using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Category;
using Application.ViewModels.Product;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Product;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class ProductTipService : ServiceBase<ProductTip> , IProductTipService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public ProductTipService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


        #region Dashboard
        public async Task<IEnumerable<ProductTipVM>> GetAllAsync(int ProductId)
        {
            return await _UoW.ProductTipRepository.GetProjectionAsync<ProductTipVM>(config: _mapper.ConfigurationProvider,
                predicate: e => !e.Deleted&& e.ProductId ==  ProductId);
        }

        public async Task<bool> AddAsync(ProductTipVM model)
        {
            try
            {
                var result = _mapper.Map<ProductTip>(model);

                await _UoW.ProductTipRepository.AddAsync(result);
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

        public async Task<bool> UpdateAsync(ProductTipVM model)
        {

            try
            {
                var result = _mapper.Map<ProductTip>(model);
                _UoW.ProductTipRepository.Update(result);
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
                var result = await _UoW.ProductTipRepository.GetByIdAsync(id);
                if (result != null)
                {

                    result.Deleted = true;
                    _UoW.ProductTipRepository.Update(result);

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
            return await _UoW.ProductTipRepository.Any(e => e.Id == id && e.Hidden != true);
        }

        public async Task<ProductTipVM?> GetAsync(int id)
        {
            return await _UoW.ProductTipRepository.GetFirstProjectionAsync<ProductTipVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id );
        }


        public async Task<SelectList> GetSelectListAsync(int? selectedId = null)
        {
            var brands = await _UoW.ProductTipRepository
                .GetProjectionAsync<SelectListVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => !e.Hidden && !e.Deleted);
            return new SelectList(brands, "Id", "Name", selectedId);
        }


        #endregion



    }
}
