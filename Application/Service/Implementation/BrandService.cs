using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Category;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class BrandService : ServiceBase<Brand>, IBrandService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public BrandService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


        #region Dashboard
        public async Task<IEnumerable<BrandVM>> GetAllAsync()
        {
            return await _UoW.BrandRepository.GetProjectionAsync<BrandVM>(config: _mapper.ConfigurationProvider,
                predicate: e => !e.Deleted);
        }

        public async Task<bool> AddAsync(BrandVM model)
        {
            try
            {
                var Brand = _mapper.Map<Brand>(model);

                await _UoW.BrandRepository.AddAsync(Brand);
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

        public async Task<bool> UpdateAsync(BrandVM model)
        {

            try
            {
                var Brand = _mapper.Map<Brand>(model);
                _UoW.BrandRepository.Update(Brand);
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
                var Brand = await _UoW.BrandRepository.GetByIdAsync(id);
                if (Brand != null)
                {

                    Brand.Deleted = true;
                    _UoW.BrandRepository.Update(Brand);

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
            return await _UoW.BrandRepository.Any(e => e.Id == id && e.Hidden != true);
        }

        public async Task<BrandVM?> GetAsync(int id)
        {
            return await _UoW.BrandRepository.GetFirstProjectionAsync<BrandVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id );
        }


        public async Task<SelectList> GetSelectListAsync(int? selectedId = null)
        {
            var brands = await _UoW.BrandRepository
                .GetProjectionAsync<SelectListVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => !e.Hidden && !e.Deleted , orderBy: e=>e.OrderBy(e=>e.DisplayOrder).ThenByDescending(e=>e.Id) );
            return new SelectList(brands, "Id", "Name", selectedId);
        }


        #endregion



    }
}
