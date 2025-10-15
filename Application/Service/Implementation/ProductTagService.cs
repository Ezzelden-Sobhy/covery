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
    public class ProductTagService : ServiceBase<ProductTag> , IProductTagService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public ProductTagService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


        #region Dashboard
        public async Task<IEnumerable<ProductTagVM>> GetAllAsync(int ProductId)
        {
            return await _UoW.ProductTagRepository.GetProjectionAsync<ProductTagVM>(config: _mapper.ConfigurationProvider,
                predicate: e => !e.Deleted );
        }

        public async Task<bool> AddAsync(ProductTagVM model)
        {
            try
            {
                var result = _mapper.Map<ProductTag>(model);

                await _UoW.ProductTagRepository.AddAsync(result);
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

        public async Task<bool> UpdateAsync(ProductTagVM model)
        {

            try
            {
                var result = _mapper.Map<ProductTag>(model);
                _UoW.ProductTagRepository.Update(result);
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
                var result = await _UoW.ProductTagRepository.GetByIdAsync(id);
                if (result != null)
                {

                    result.Deleted = true;
                    _UoW.ProductTagRepository.Update(result);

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
            return await _UoW.ProductTagRepository.Any(e => e.Id == id && e.Hidden != true);
        }

        public async Task<ProductTagVM?> GetAsync(int id)
        {
            return await _UoW.ProductTagRepository.GetFirstProjectionAsync<ProductTagVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id );
        }


        public async Task<SelectList> GetSelectListAsync(int? selectedId = null)
        {
            var brands = await _UoW.ProductTagRepository
                .GetProjectionAsync<SelectListVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => !e.Hidden && !e.Deleted);
            return new SelectList(brands, "Id", "Name", selectedId);
        }


        #endregion



    }
}
