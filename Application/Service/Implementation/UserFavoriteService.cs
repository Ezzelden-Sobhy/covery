using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.HomePage;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.UnitOfWork;
using DocumentFormat.OpenXml.Spreadsheet;
using Domain.Models.Product;
using Microsoft.EntityFrameworkCore;


namespace Application.Service.Implementation
{
    public class UserFavoriteService : ServiceBase<UserFavorite> , IUserFavoriteService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public UserFavoriteService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


        public async Task<bool> IsFavorite(string userId, int productId)
        {
            var UserFavorite = await _UoW.UserFavoriteRepository .GetQuery()
                .Where(e => e.UserId == userId && e.ProductId == productId)
                .AsNoTracking()
                .FirstOrDefaultAsync();
            return UserFavorite != null;
        }

        public async Task<IEnumerable<UserFavorite>> GetUserProductFavoriteAsync(string userId, List<int> ProductIds)
        {
            return await _UoW.UserFavoriteRepository.GetQuery().Where(e => e.UserId == userId && ProductIds.Contains(e.ProductId))  .AsNoTracking().ToListAsync();
        }

        public async Task<bool> ChangeFavoriteStatus(string userId, int productId)
        {
            var productExists = await AnyAsync(productId);
            if (!productExists)
            {
                return false; 
            }

            var favLocation = await _UoW.UserFavoriteRepository.GetFirstAsync(e => e.ProductId == productId && e.UserId == userId , isTracked: false);

            if (favLocation == null)
            {
                await _UoW.UserFavoriteRepository.AddAsync(new UserFavorite { ProductId = productId, UserId = userId });
            }
            else
            {
                _UoW.UserFavoriteRepository.Delete(favLocation);
            }

            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
            {
                return true;
            }
            return false;

        }


        private async Task<bool> AnyAsync(int id)
        {
            return await _UoW.ProductRepository.Any(e => e.Id == id && !e.Deleted && !e.Hidden);
        }

        public async Task<IEnumerable<int>> GetUserFavoritesAsync(string userId)
        {
              var favoriteProductIds = await _UoW.UserFavoriteRepository.GetQuery()
                .Where(f => f.UserId == userId)
                .AsNoTracking()
                .Select(f => f.ProductId)
                .ToListAsync();
            return favoriteProductIds;
        }


        public async Task<IEnumerable<SectionProductLightVM>> GetFavoriteDtosAsync(string userId, string language)
        {
            var result = await _UoW.UserFavoriteRepository
                .GetQuery()
                .Where(q => q.UserId == userId)
                .AsNoTracking()
                .Select(e => e.Product)
                .OrderBy(e => e.DisplayOrder)
                .ThenByDescending(e => e.Id)
                .ProjectTo<SectionProductLightVM>(_mapper.ConfigurationProvider, new { language , userId })
                .ToListAsync();
            return result ?? Enumerable.Empty<SectionProductLightVM>();
        }





    }





}



