using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Category;
using Application.ViewModels.Users;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class NationalityService : ServiceBase<Nationality>, INationalityService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public NationalityService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }

        #region Dashboard

        public async Task<IEnumerable<NationalityVM>> GetAllAsync()
        {
            return await _UoW.NationalityRepository.GetProjectionAsync<NationalityVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => !e.Deleted);
        }
        public async Task<bool> AddAsync(NationalityVM NationalityVM)
        {
            try
            {
                var nationality = _mapper.Map<Nationality>(NationalityVM);

                await _UoW.NationalityRepository.AddAsync(nationality);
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
        public async Task<bool> UpdateAsync(NationalityVM NationalityVM)
        {

            try
            {
                var nationality = _mapper.Map<Nationality>(NationalityVM);
                _UoW.NationalityRepository.Update(nationality);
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
                var nationality = await _UoW.NationalityRepository.GetByIdAsync(id);
                if (nationality != null)
                {

                    nationality.Deleted = true;
                    _UoW.NationalityRepository.Update(nationality);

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
            return await _UoW.NationalityRepository.Any(e => e.Id == id && e.Hidden != true);
        }


        public async Task<IEnumerable<SelectListVM>?> GetAllVmAsync(string language, bool both = false)
        {
            {

                return await _UoW.NationalityRepository.GetProjectionAsync<SelectListVM>(config: _mapper.ConfigurationProvider, language: language,
                   predicate: e => both || e.Hidden == both,
                   orderBy: e => e.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id));
            }
        }

        public async Task<SelectList> GetSelectListAsync( int? selectedId = null , string? language = null , bool both = false)
        {
            var get = await GetAllVmAsync(language, both);
            return new SelectList(get, "Id", "Name", selectedId);
        }

        public async Task<NationalityVM?> GetAsync(int id)
        {
            return await _UoW.NationalityRepository.GetFirstProjectionAsync<NationalityVM>(config: _mapper.ConfigurationProvider, predicate: e => e.Id == id);
        }

        #endregion




    }
}
