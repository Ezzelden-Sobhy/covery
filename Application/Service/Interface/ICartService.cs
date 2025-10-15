using Application.Service.Interface.Base;
using Application.ViewModels;
using Application.ViewModels.Cart;
using Domain.Models.Cart;


namespace Application.Service.Interface
{
    public interface ICartService : IService
    {
       public  Task<ResponseModel> AddToCartAsync(int productId, int quantity, List<int> selectedAttributeValues, string userId , string? language = null);
        public Task<int> GetCartCount();
        public Task<CartProductVM> GetMyCart(string userId, string? language = null);
        public Task<bool> MinusAsync(int cartItemId);
        public  Task<ResponseModel> PlusAsync(int cartItemId);
        public Task<bool> RemoveAsync(int cartItemId);
        public Task<Cart> GetByIdAndClient(int cartId, string userId);
        public void UpdateCartItemPrices(CartItem cartItem, decimal totalPrice, decimal taxRate, bool priceIncludedTax);

        public Task RecalculateCartTotalsAsync(Cart cart, bool priceIncludedTax);
        public Task<(bool isAvailable, string message)> CheckStockAvailabilityAsync(int productId, int? combinationId, int requestedQuantity, string? language = null);
        Task<Cart?> GetCartByUserIdAsync(string userId);
        Task<bool> DeleteInactiveCartsAsync();
    }
}
