using Application.Service.Interface.Base;
using Application.ViewModels.HomePage;
using Domain.Models.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Interface
{
    public interface IUserFavoriteService : IService
    {
       public Task<bool> ChangeFavoriteStatus(string userId, int productId);
        public Task<IEnumerable<SectionProductLightVM>> GetFavoriteDtosAsync(string UserId, string language);
        public Task<IEnumerable<UserFavorite>> GetUserProductFavoriteAsync(string userId, List<int> ProductIds);
        public Task<bool> IsFavorite(string userId, int productId);
        public  Task<IEnumerable<int>> GetUserFavoritesAsync(string userId);

    }
}
