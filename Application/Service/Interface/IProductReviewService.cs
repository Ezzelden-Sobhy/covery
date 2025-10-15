using Application.Service.Interface.Base;
using Application.ViewModels.Product;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface IProductReviewService : IService
    {

        #region Dashboard 
        public Task<bool> AddAsync(ProductReviewVM model);
        public Task<JqueryDataTablesPagedResults<ProductReviewDataTable>> GetDataTableAsync(JqueryDataTablesParameters table , int? productId = null);
        Task<bool> ApproveSelectedByIdsAsync(List<int> ids);
        Task<bool> DeleteSelectedByIdsAsync(List<int> ids);
        #endregion


        #region Other 
        public Task<bool> AnyAsync(int id);
        public Task<bool> DeleteAsync(int id);
        public Task<ProductReviewVM?> GetAsync(int id);
        public Task<bool> UpdateAsync(ProductReviewVM model);


        #endregion
    }
}
