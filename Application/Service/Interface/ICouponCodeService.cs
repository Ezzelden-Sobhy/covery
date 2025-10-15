using Application.Service.Interface.Base;
using Application.ViewModels;
using Application.ViewModels.Coupon;
using Domain.Models.Coupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface ICouponCodeService : IService
    {
        #region Dashboard
        public Task<bool> AddAsync(CouponCode model);
        public Task<bool> AnyAsync(int id);
        public Task<bool> DeleteAsync(int id);
        public Task<IEnumerable<CouponCodeVM>?> GetAllAsync();
        public Task<CouponCodeVM?> GetAsync(int id);
        public Task<bool> UpdateAsync(CouponCodeVM model);
        #endregion



        #region Web

        public  Task<ResponseModel> ActivateCouponCode(string code, string userId, int orderId);

        public Task<ResponseModel> RemoveCouponCode(string userId, int orderId);


        public Task<CouponCode?> GetCouponByCodeAsync(string code);



        #endregion






    }
}
