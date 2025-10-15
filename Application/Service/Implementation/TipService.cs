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
    public class TipService : ServiceBase<Tip> , ITipService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public TipService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


        #region Dashboard
        public async Task<IEnumerable<TipVM>> GetAllAsync()
        {
            return await _UoW.TipRepository.GetProjectionAsync<TipVM>(config: _mapper.ConfigurationProvider,
                predicate: e => !e.Deleted , orderBy: e=>e.OrderBy(e=>e.DisplayOrder).ThenByDescending(e=>e.Id));
        }

        public async Task<bool> AddAsync(TipVM model)
        {
            try
            {
                var result = _mapper.Map<Tip>(model);

                await _UoW.TipRepository.AddAsync(result);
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

        public async Task<bool> UpdateAsync(TipVM model)
        {

            try
            {
                var result = _mapper.Map<Tip>(model);
                _UoW.TipRepository.Update(result);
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
                var result = await _UoW.TipRepository.GetByIdAsync(id);
                if (result != null)
                {

                    result.Deleted = true;
                    _UoW.TipRepository.Update(result);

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
            return await _UoW.TipRepository.Any(e => e.Id == id && e.Hidden != true);
        }

        public async Task<TipVM?> GetAsync(int id)
        {
            return await _UoW.TipRepository.GetFirstProjectionAsync<TipVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id );
        }


        #endregion



    }
}
