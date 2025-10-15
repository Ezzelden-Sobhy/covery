using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.City;
using Application.ViewModels.Users;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.City;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class UserAddressService : ServiceBase<UserAddress>, IUserAddressService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public UserAddressService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }

        #region Dashboard
        public async Task<IEnumerable<UserAddressVM>> GetAllAsync(string userId)
        {
            return await _UoW.UserAddressRepository.GetProjectionAsync<UserAddressVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.UserId == userId && !e.Deleted );
        }
        public async Task<bool> AddAsync(UserAddressVM models)
        {
            try
            {
                var result = _mapper.Map<UserAddress>(models);

                await _UoW.UserAddressRepository.AddAsync(result);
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
        public async Task<bool> UpdateAsync(UserAddressVM cityVM)
        {

            try
            {
                var result = _mapper.Map<UserAddress>(cityVM);
                _UoW.UserAddressRepository.Update(result);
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
        public async Task<UserAddressVM?> GetAsync(int id)
        {
            return await _UoW.UserAddressRepository.GetFirstProjectionAsync<UserAddressVM>(config: _mapper.ConfigurationProvider, predicate: e => e.Id == id);
        }

        public async Task<UserAddress?> GetAddressAsync(int id)
        {
            return await _UoW.UserAddressRepository.GetQuery()
                .Include(e => e.City)
                .FirstOrDefaultAsync(e => e.Id == id &&!e.Deleted);
        }
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var result = await _UoW.UserAddressRepository.GetByIdAsync(id);
                if (result != null)
                {

                    result.Deleted = true;
                    _UoW.UserAddressRepository.Update(result);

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
            return await _UoW.UserAddressRepository.Any(e => e.Id == id && e.Hidden != true);
        }

        #endregion




    }
}
