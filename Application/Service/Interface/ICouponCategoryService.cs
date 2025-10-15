using Application.Service.Interface.Base;
using Application.ViewModels;
using Domain.Models.Coupon;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface ICouponCategoryService : IService
    {
      public   Task<JqueryDataTablesPagedResults<CouponCategoryVM>> GetAllDataTable(JqueryDataTablesParameters table, int id);
        public Task<bool> AddAsync(CouponCodeWithCategory model);
        public Task<bool> AddCategoriesAsync(int couponeId, IEnumerable<int> catIds);
        public Task<bool> DeleteAsync(int Id);
    }
}
