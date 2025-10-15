using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Data.UnitOfWork;
using Data.Context;
using AutoMapper.QueryableExtensions;
using Domain.Models;
using Application.ViewModels.Product;

namespace Application.Service.Implementation
{
    public class ProductReviewTipService : ServiceBase<ReviewTip> , IProductReviewTipService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public ProductReviewTipService(IMapper mapper, UnitOfWork uoW )
        {
            _mapper = mapper;
            _UoW = uoW;
        }

        #region Dashboard
        public async Task<IEnumerable<ProductReviewTipVM>?> GetAllAsync(int productId)
        {
            var categories =  await _UoW.ProductReviewTipRepository.GetProjectionAsync<ProductReviewTipVM>(config: _mapper.ConfigurationProvider,
                predicate: e => !e.Deleted && e.ProductId == productId, orderBy: e => e.OrderByDescending(e => e.DisplayOrder).ThenByDescending(e => e.Id));

            return categories ;
        }
        public async Task<ProductReviewTipVM?> GetAsync(int id)
        {
            return await _UoW.ProductReviewTipRepository.GetFirstProjectionAsync<ProductReviewTipVM>(config: _mapper.ConfigurationProvider, predicate: e => e.Id == id);
        }
        public async Task<bool> AddAsync(ProductReviewTipVM model)
        {
            try
            { 
                var reviewTip = _mapper.Map<ProductReviewTip>(model);
                await _UoW.ProductReviewTipRepository.AddAsync(reviewTip);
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
        public async Task<bool> UpdateAsync(ProductReviewTipVM model)
        {

            try
            {
                var reviewTip = _mapper.Map<ProductReviewTip>(model);
                _UoW.ProductReviewTipRepository.Update(reviewTip);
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
                var result = await _UoW.ProductReviewTipRepository.GetByIdAsync(id);
                if (result != null)
                {

                    result.Deleted = true;
                    _UoW.ProductReviewTipRepository.Update(result);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        PushLog(Message(CommandResultType.DeleteSuccess));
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
            return await _UoW.ProductReviewTipRepository.Any(e =>e.Id == id  );
        }
        #endregion





    }
}