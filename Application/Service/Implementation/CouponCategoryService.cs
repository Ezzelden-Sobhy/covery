using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Product;
using AutoMapper;
using Data.UnitOfWork;

using Domain.Models;
using Domain.Models.Coupon;
using Domain.Models.Product;
using Domain.Models.Sections;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.EntityFrameworkCore;


namespace Application.Service.Implementation
{
    public class CouponCategoryService : ServiceBase<CouponCodeWithCategory> , ICouponCategoryService
    {
        private readonly UnitOfWork _UoW;
        private readonly IMapper  _mapper;

        public CouponCategoryService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


        #region Dashboard
        public async Task<JqueryDataTablesPagedResults<CouponCategoryVM>> GetAllDataTable(JqueryDataTablesParameters table, int id)
        {
            var q = table?.Search?.Value?.ToLower() ?? string.Empty;

            var result = await _UoW.CouponCodeWithCategoryRepository.GetDataTableProjectionAsync<CouponCategoryVM>(
                query: query =>
                {
                    query = query.Where(e => !e.Deleted && e.CouponCodeId == id);

                    if (!string.IsNullOrWhiteSpace(q))
                    {
                        query = query.Where(e =>
                            (e.Category != null && e.Category.EnName.ToLower().Contains(q)) ||
                            (e.Category != null && e.Category.ArName.ToLower().Contains(q)) 
                        );
                    }

                    query = query.OrderByDescending(e => e.CreatedOnUtc);

                    return query;
                },
                table: table,
                config: _mapper.ConfigurationProvider
            );

            return result;
        }

        public async Task<bool> AddAsync(CouponCodeWithCategory model)
        {
            try
            {


                await _UoW.CouponCodeWithCategoryRepository.AddAsync(model);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.CreationSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            PushLog(Message(CommandResultType.CreationFailed));
            return false;

        }
        public async Task<bool> DeleteAsync(int Id)
        {
            try
            {
                var result = await _UoW.CouponCodeWithCategoryRepository.GetFirstAsync(e => e.Id == Id);
                if (result == null)
                    return false;

                _UoW.CouponCodeWithCategoryRepository.Delete(result);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.DeleteSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.DeleteFailed));

            return false;
        }
        public async Task<bool> AddCategoriesAsync(int couponeId, IEnumerable<int> catIds)
        {
            var categories = catIds.Select(categoryId => new CouponCodeWithCategory
            {
                CouponCodeId = couponeId,
                CategoryId = categoryId,
                DisplayOrder = 10,
            });

             await _UoW.CouponCodeWithCategoryRepository.AddRangeAsync(categories);
            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
            {
                PushLog(Message(CommandResultType.CreationSuccess));
                return true;
            }
            PushLog(Message(CommandResultType.CreationFailed));
            return false;
        }

        #endregion

    }
}
