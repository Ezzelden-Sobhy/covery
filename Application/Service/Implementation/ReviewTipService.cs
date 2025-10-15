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
    public class ReviewTipService : ServiceBase<ReviewTip> , IReviewTipService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public ReviewTipService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }

        #region Dashboard
        public async Task<IEnumerable<ReviewTipVM>?> GetAllAsync()
        {
            var categories =  await _UoW.ReviewTipRepository.GetProjectionAsync<ReviewTipVM>(config: _mapper.ConfigurationProvider,
                predicate: e => !e.Deleted, orderBy: e => e.OrderByDescending(e => e.DisplayOrder).ThenByDescending(e => e.Id));

            return categories ;
        }
        public async Task<ReviewTipVM?> GetAsync(int id)
        {
            return await _UoW.ReviewTipRepository.GetFirstProjectionAsync<ReviewTipVM>(config: _mapper.ConfigurationProvider, predicate: e => e.Id == id);
        }
        public async Task<bool> AddAsync(ReviewTipVM model)
        {
            try
            { 
                var reviewTip = _mapper.Map<ReviewTip>(model);
                await _UoW.ReviewTipRepository.AddAsync(reviewTip);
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
        public async Task<bool> UpdateAsync(ReviewTipVM model)
        {

            try
            {
                var reviewTip = _mapper.Map<ReviewTip>(model);
                _UoW.ReviewTipRepository.Update(reviewTip);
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
                var result = await _UoW.ReviewTipRepository.GetByIdAsync(id);
                if (result != null)
                {

                    result.Deleted = true;
                    _UoW.ReviewTipRepository.Update(result);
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
            return await _UoW.ReviewTipRepository.Any(e =>e.Id == id  );
        }
        #endregion





    }
}