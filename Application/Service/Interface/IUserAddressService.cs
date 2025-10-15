using Application.Service.Interface.Base;
using Application.ViewModels.Users;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface IUserAddressService : IService
    {
        public Task<bool> AddAsync(UserAddressVM models);
        public Task<bool> AnyAsync(int id);
        public Task<bool> DeleteAsync(int id);
        public Task<IEnumerable<UserAddressVM>> GetAllAsync(string userId);
        public Task<UserAddressVM?> GetAsync(int id);
        public Task<bool> UpdateAsync(UserAddressVM cityVM);
        public  Task<UserAddress?> GetAddressAsync(int id);

    }
}
