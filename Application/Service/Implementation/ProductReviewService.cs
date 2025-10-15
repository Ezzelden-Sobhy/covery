using Application.Service.Helpers;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Product;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Product;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class ProductReviewService : ServiceBase<ProductReview> , IProductReviewService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public ProductReviewService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


        #region Dashboard


        public async Task<JqueryDataTablesPagedResults<ProductReviewDataTable>> GetDataTableAsync(JqueryDataTablesParameters table, int? productId = null)
        {
            var q = table.Search.Value.ToLower();

            return await _UoW.ProductReviewRepository.GetDataTableProjectionAsync<ProductReviewDataTable>(
                query: query =>
                {
                    query = query.Where(e => productId == null || e.ProductId == productId);

                    if (!string.IsNullOrWhiteSpace(q))
                    {
                        query = query.Where(e =>
                            e.User.Email.ToLower().Contains(q) ||
                            e.Product.EnName.ToLower().Contains(q) ||
                            e.Note.ToLower().Contains(q) 
                        );
                    }
                    return query;
                },
                table: table,
                config: _mapper.ConfigurationProvider
            );
        }


        public async Task<bool> AddAsync(ProductReviewVM model)
        {
            try
            {
                var result = _mapper.Map<ProductReview>(model);

                await _UoW.ProductReviewRepository.AddAsync(result);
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


        public async Task<bool> ApproveSelectedByIdsAsync(List<int> ids)
        {
            try
            {
                var reviews = await _UoW.ProductReviewRepository.GetQuery()
                    .Where(u => ids.Contains(u.Id))
                    .ToListAsync();
                
                if (reviews == null || !reviews.Any())
                    return false;

                // Approve reviews and mark them as updated
                foreach (var review in reviews)
                {
                    review.IsApproved = true;
                    review.UpdatedOnUtc = Extantion.AddUtcTime();
                    _UoW.ProductReviewRepository.Update(review);
                }
                // Save changes and validate
                if (await _UoW.SaveChangesAsync(isTransaction: false) <= 0)
                {
                    PushLog(Message(CommandResultType.UpdateFailed));
                    return false;
                }
                PushLog(Message(CommandResultType.CreationSuccess));

                // Update Product Ratings
                await UpdateProductRating(reviews.Select(r => r.ProductId).Distinct().ToList());
                
                return true;
            }
            catch (Exception e)
            {
                PushLog(Message(CommandResultType.UpdateFailed));
                return false;
            }
        }



        
        private async Task UpdateProductRating(List<int> productIds)
        {
            var allApprovedReviews = await _UoW.ProductReviewRepository.GetQuery()
                .Where(u => productIds.Contains(u.ProductId) && u.IsApproved)
                .ToListAsync();
                
                
            var productReviewGroups = allApprovedReviews
                .GroupBy(r => r.ProductId)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(r => new ReviewVM { Rating = (int)r.Rate }).ToList()
                );
   
            foreach (var productId in productReviewGroups.Keys)
            {
                var productRatings = HelperMethods.CalculateStarPercentages(productReviewGroups[productId]);
                
                var productRating = await _UoW.ProductRatingRepository.GetQuery()
                    .FirstOrDefaultAsync(e => e.ProductId == productId);

                productRating ??= new ProductRating { ProductId = productId };

                // Update ratings safely using TryGetValue
                productRating.Star1Rate = productRatings.TryGetValue(1, out var rate1) ? rate1 : 0;
                productRating.Star2Rate = productRatings.TryGetValue(2, out var rate2) ? rate2 : 0;
                productRating.Star3Rate = productRatings.TryGetValue(3, out var rate3) ? rate3 : 0;
                productRating.Star4Rate = productRatings.TryGetValue(4, out var rate4) ? rate4 : 0;
                productRating.Star5Rate = productRatings.TryGetValue(5, out var rate5) ? rate5 : 0;

                if (productRating.Id == 0)
                    await _UoW.ProductRatingRepository.AddAsync(productRating);
                else
                {
                    productRating.UpdatedOnUtc = Extantion.AddUtcTime();
                    _UoW.ProductRatingRepository.Update(productRating);

                }

                await _UoW.SaveChangesAsync(isTransaction: false);
            }
            
        }
        
        
        public async Task<bool> DeleteSelectedByIdsAsync(List<int> ids)
        {
            try
            {
                var reviews = await _UoW.ProductReviewRepository.GetQuery()
                    .Where(u => ids.Contains(u.Id))
                    .ToListAsync();

                if (reviews == null || !reviews.Any())
                {
                    return false;
                }

                foreach (var review in reviews)
                {
                    review.IsRejected = true;
                    review.UpdatedOnUtc = Extantion.AddUtcTime();

                    _UoW.ProductReviewRepository.Update(review);
                }

                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.CreationSuccess));
                    return true;
                }

                PushLog(Message(CommandResultType.UpdateFailed));
                return false;
            }
            catch (Exception e)
            {
                PushLog(Message(CommandResultType.UpdateFailed));
                return false;
            }
        }

        #endregion


        #region Other

        public async Task<bool> UpdateAsync(ProductReviewVM model)
        {

            try
            {
                var result = _mapper.Map<ProductReview>(model);
                _UoW.ProductReviewRepository.Update(result);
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
                var result = await _UoW.ProductReviewRepository.GetByIdAsync(id);
                if (result != null)
                {

                    result.Deleted = true;
                    _UoW.ProductReviewRepository.Update(result);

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
            return await _UoW.ProductReviewRepository.Any(e => e.Id == id);
        }
        public async Task<ProductReviewVM?> GetAsync(int id)
        {
            return await _UoW.ProductTipRepository.GetFirstProjectionAsync<ProductReviewVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id );
        }

        #endregion





    }
}
