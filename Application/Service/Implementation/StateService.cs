using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.Service.Interface.Cache;
using Application.ViewModels;
using AutoMapper;
using Data.Service;
using Data.UnitOfWork;
using Domain.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Service.Implementation
{
    public class StateService : ServiceBase<StateService>,  IStateService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly ICacheService _cache;
        public StateService(IMapper mapper, UnitOfWork uoW, ICacheService cache)
        {
            _mapper = mapper;
            _UoW = uoW;
            _cache = cache;
        }

        #region Dashboard

        public async Task<IEnumerable<StateVM>> GetAllAsync()
        {
            return await _UoW.StateRepository.GetProjectionAsync<StateVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => !e.Deleted);
        }
        public async Task<bool> AddAsync(StateVM stateVM)
        {
            try
            {
                var state = _mapper.Map<State>(stateVM);

                await _UoW.StateRepository.AddAsync(state);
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
        public async Task<bool> UpdateAsync(StateVM stateVM)
        {

            try
            {
                var state = _mapper.Map<State>(stateVM);
                _UoW.StateRepository.Update(state);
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
                var State = await _UoW.StateRepository.GetByIdAsync(id);
                if (State != null)
                {

                    State.Deleted = true;
                    _UoW.StateRepository.Update(State);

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
            return await _UoW.StateRepository.Any(e => e.Id == id && e.Hidden != true);
        }
        public async Task<IEnumerable<StateLightVM>?> GetVmAsync(string? language = null )
        {
            var key = $"get_states_{language}";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<IEnumerable<StateLightVM>>(key);

            // otherwise load from DB...
            var states = await _UoW.StateRepository.GetProjectionAsync<StateLightVM>(config: _mapper.ConfigurationProvider, language: language,
                predicate: e => !e.Deleted && !e.Hidden);
            // then cache it for 5 minutes
            await _cache.SetAsync(key, states ?? new List<StateLightVM>(), Config.AbsoluteExpirationMinute);
            return states;
        }
        public async Task<SelectList> GetSelectListAsync( string? language = null ,int? selectedId = null)
        {
            var get = await GetVmAsync(language);

            return new SelectList(get, "Id", "Name", selectedId);
        }
        public async Task<StateVM?> GetAsync(int id)
        {
            return await _UoW.StateRepository.GetFirstProjectionAsync<StateVM>(config: _mapper.ConfigurationProvider, predicate: e => e.Id == id);
        }

        #endregion




    }
}
