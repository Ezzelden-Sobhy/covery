using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Cart;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.AttributeCombination;
using Domain.Models.Cart;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Application.Service.Implementation
{
    public class CartService : ServiceBase<Cart>, ICartService
    {
        private readonly IMapper _mapper;
        private readonly IConfigurationService _configurationService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IErrorMessageService _errorMessageService;

        private readonly UnitOfWork _UoW;
        public CartService(IMapper mapper, UnitOfWork uoW, IConfigurationService configurationService, IHttpContextAccessor httpContextAccessor, IErrorMessageService errorMessageService)
        {
            _mapper = mapper;
            _UoW = uoW;
            _configurationService = configurationService;
            _httpContextAccessor = httpContextAccessor;
            _errorMessageService = errorMessageService;
        }


        #region Add To Cart

        public async Task<ResponseModel> AddToCartAsync(int productId, int quantity, List<int> selectedAttributeValues, string userId, string? language = null)
        {
            var priceIncludedTax = await _configurationService.AddTaxToProduct();

            var product = await GetProductWithDetailsAsync(productId);
            if (product == null)
                return new ResponseModel { Result = ResponseStatus.Failed.ToString(), Msg = "Product not found." };

            var (totalPrice, attributes, combinationId, variantId) =
                await CalculateTotalPriceAndAttributesAsync(product, selectedAttributeValues, false);

            var (isAvailable, stockMessage) =
                await CheckStockAvailabilityAsync(productId, combinationId, quantity, language);

            if (!isAvailable)
                return new ResponseModel { Result = ResponseStatus.Failed.ToString(), Msg = stockMessage };

            var cart = await GetOrCreateCartAsync(userId);
            var cartItem = await GetOrCreateCartItemAsync(cart, productId, combinationId, quantity, variantId);

            cartItem.NotReturnable = product.NotReturnable;
            cartItem.AllowCustomerReviews = product.AllowCustomerReviews;

            UpdateCartItemPrices(cartItem, totalPrice, product.TaxCategory.Rate, priceIncludedTax);


            await UpdateCartItemAttributesAsync(cartItem, attributes);

            // Recalculate cart totals
            await RecalculateCartTotalsAsync(cart, priceIncludedTax);

            _UoW.CartRepository.Update(cart);
            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                return new ResponseModel { Result = ResponseStatus.Success.ToString(), Msg = "Product added to cart successfully." };


            return new ResponseModel { Result = ResponseStatus.Failed.ToString(), Msg = "Failed to add product to cart." };
        }

        #region Utilities
        private async Task<Domain.Models.Product.Product> GetProductWithDetailsAsync(int productId)
        {
            return await _UoW.ProductRepository.GetQuery()
                .Include(p => p.TaxCategory)
                .FirstOrDefaultAsync(p => p.Id == productId);
        }
        private async Task<(decimal TotalPrice, List<CartItemAttribute> Attributes, int? CombinationId, int? VariantId)> CalculateTotalPriceAndAttributesAsync(Domain.Models.Product.Product product, List<int> selectedAttributeValues, bool updateQuantity = false)
        {
            if (selectedAttributeValues?.Any() == true)
            {
                var combination = await GetMatchingCombinationAsync(product.Id, selectedAttributeValues);
                if (combination != null)
                {
                    var attributes = new List<CartItemAttribute>();

                    if (!updateQuantity)
                    {
                        foreach (var combinationValue in combination.CombinationValues)
                        {
                            attributes.Add(new CartItemAttribute
                            {
                                ProductAttributeMappingId = combinationValue.ProductAttributeValue.ProductAttributeMappingId.Value,
                                ProductAttributeValueId = combinationValue.ProductAttributeValueId
                            });
                        }
                    }


                    return (combination.Price, attributes, combination.Id, combination.VariantId);
                }
            }
            decimal totalPrice = product.Price.ProductPrice.Value;
            var cartAttributes = new List<CartItemAttribute>();

            // If no combination found or no attributes selected, use base product price
            #region Not Used now


            //if (selectedAttributeValues?.Any() == true)
            //{
            //    var attributeValues = product.ProductAttributeMappings
            //        .SelectMany(pam => pam.AttributeValues)
            //        .Where(av => selectedAttributeValues.Contains(av.Id) && !av.Deleted && !av.Hidden);

            //    foreach (var attributeValue in attributeValues)
            //    {
            //        totalPrice += attributeValue.Price;
            //        cartAttributes.Add(new CartItemAttribute
            //        {
            //            ProductAttributeMappingId = attributeValue.ProductAttributeMappingId.Value,
            //            ProductAttributeValueId = attributeValue.Id
            //        });
            //    }
            //}

            #endregion



            return (totalPrice, cartAttributes, null, null);
        }
        private async Task<ProductAttributeCombination> GetMatchingCombinationAsync(int productId, List<int> selectedAttributeValues)
        {
            if (selectedAttributeValues == null || !selectedAttributeValues.Any())
                return null;

            var combinations = await _UoW.ProductAttributeCombinationRepository
                .GetQuery()
                .Include(pac => pac.CombinationValues)
                .ThenInclude(cv => cv.ProductAttributeValue)
                .Include(pac => pac.WarehouseStock)
                .Where(pac => pac.ProductId == productId && pac.Published)
                .ToListAsync();

            foreach (var combination in combinations)
            {
                var combinationValueIds = combination.CombinationValues
                    .Select(cv => cv.ProductAttributeValueId)
                    .ToList();

                if (combinationValueIds.Count == selectedAttributeValues.Count &&
                    combinationValueIds.All(selectedAttributeValues.Contains))
                {
                    return combination;
                }
            }

            return null;
        }
        private async Task<Cart> GetOrCreateCartAsync(string userId)
        {
            try
            {
                Cart? cart = await GetCartAsync(userId);

                if (cart == null)
                {
                    cart = new Cart
                    {
                        UserId = userId,
                        CreatedOnUtc = DateTime.UtcNow,
                        UpdatedOnUtc = DateTime.UtcNow,
                        CartItems = new List<CartItem>()
                    };
                    await _UoW.CartRepository.AddAsync(cart);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        PushLog(Message(CommandResultType.CreationSuccess));
                    }
                    else
                    {
                        PushLog(Message(CommandResultType.CreationFailed));
                    }
                }

                return cart;
            }
            catch (Exception ex)
            {
                PushLog($"An error occurred while getting or creating the cart: {ex.Message}");
                throw;
            }
        }
        private async Task<Cart?> GetCartAsync(string userId)
        {
            return await _UoW.CartRepository.GetQuery()
            .Include(c => c.CartItems.Where(e => !e.Deleted))
            .FirstOrDefaultAsync(c => c.UserId == userId && !c.Deleted && !c.MovedToCart);
        }
        private async Task<CartItem> GetOrCreateCartItemAsync(Cart cart, int productId, int? combinationId, int quantity, int? variantId = null)
        {
            CartItem cartItem;

            // case 1: product-with-combination
            if (combinationId.HasValue)
            {
                cartItem = cart.CartItems.FirstOrDefault(ci =>
                    ci.ProductId == productId &&
                    ci.ProductAttributeCombinationId == combinationId &&
                    !ci.Deleted);

                if (cartItem != null)
                {
                    cartItem.Quantity = quantity;
                    _UoW.CartItemRepository.Update(cartItem);
                    return cartItem;
                }

                cartItem = new CartItem
                {
                    CartId = cart.Id,
                    VariantId = variantId,
                    ProductId = productId,
                    ProductAttributeCombinationId = combinationId,
                    Quantity = quantity,
                    CartItemAttributes = new List<CartItemAttribute>()
                };
            }

            // Case 2: Product without combination
            else
            {
                cartItem = cart.CartItems.FirstOrDefault(ci =>
                    ci.ProductId == productId &&
                    !ci.ProductAttributeCombinationId.HasValue &&
                    !ci.Deleted);

                if (cartItem != null)
                {
                    cartItem.Quantity = quantity;
                    _UoW.CartItemRepository.Update(cartItem);
                    return cartItem;
                }

                cartItem = new CartItem
                {
                    VariantId = variantId,
                    CartId = cart.Id,
                    ProductId = productId,
                    ProductAttributeCombinationId = null,
                    Quantity = quantity,
                    CartItemAttributes = new List<CartItemAttribute>()
                };
            }

            cart.CartItems.Add(cartItem);
            await _UoW.CartItemRepository.AddAsync(cartItem);
            return cartItem;
        }
        public void UpdateCartItemPrices(CartItem cartItem, decimal totalPrice, decimal taxRate, bool priceIncludedTax)
        {
            cartItem.Price = totalPrice;
            cartItem.TaxPercentage = taxRate;
            cartItem.Tax = totalPrice.CalculateTaxFromPriceWithoutTax((double)taxRate);
            //if (priceIncludedTax)
            //{
            //    cartItem.Tax = totalPrice.CalculateTaxFromPriceWithTax((double)taxRate);
            //}
            //else
            //{
            //    cartItem.Tax = totalPrice.CalculateTaxFromPriceWithoutTax((double)taxRate);
            //}

            cartItem.TotalItemPrice = cartItem.Price * cartItem.Quantity;
        }
        private async Task UpdateCartItemAttributesAsync(CartItem cartItem, List<CartItemAttribute> newAttributes)
        {
            if (cartItem.CartItemAttributes == null || !cartItem.CartItemAttributes.Any())
                cartItem.CartItemAttributes = new List<CartItemAttribute>();

            var existingAttributes = cartItem.CartItemAttributes.ToList();
            if (existingAttributes != null && existingAttributes.Any())
                foreach (var existingAttribute in existingAttributes)
                {
                    _UoW.CartItemAttributeRepository.Delete(existingAttribute);
                }

            cartItem.CartItemAttributes.Clear();
            foreach (var attribute in newAttributes)
            {
                cartItem.CartItemAttributes.Add(attribute);
            }
        }
        public async Task RecalculateCartTotalsAsync(Cart cart, bool priceIncludedTax)
        {
            if (priceIncludedTax)
            {
                decimal subtotalWithVAT = cart.CartItems.Where(e => !e.Deleted)
                    .Sum(item => item.Price * item.Quantity);

                cart.Subtotal = Math.Round(subtotalWithVAT, 2);

                // Calculate net amount (for internal calculations)
                //decimal subtotalNet = cart.CartItems.Where(e => !e.Deleted)
                //    .Sum(item => item.GetTotalNetPrice(priceIncludedTax));

                // cart.SubtotalNet = Math.Round(subtotalNet, 2);
                cart.SubtotalNet = Math.Round(subtotalWithVAT, 2);


                decimal totalAfterDiscount = cart.Subtotal - cart.DiscountAmount;
                cart.TotalPriceAfterDiscount = Math.Round(totalAfterDiscount, 2);

                decimal totalVAT = 0;
                decimal discountRatio = cart.Subtotal > 0 ? cart.DiscountAmount / cart.Subtotal : 0;

                foreach (var item in cart.CartItems.Where(e => !e.Deleted))
                {
                    decimal itemTotal = item.Price * item.Quantity;
                    decimal itemAfterDiscount = itemTotal * (1 - discountRatio);

                    decimal itemVAT = itemAfterDiscount.CalculateTaxFromPriceWithoutTax((double)item.TaxPercentage);
                    totalVAT += itemVAT;
                }

                cart.VAT = Math.Round(totalVAT, 2);
                cart.GrandTotal = Math.Round(cart.TotalPriceAfterDiscount, 2);
            }
            else
            {
                decimal subtotalNet = cart.CartItems.Where(e => !e.Deleted)
                    .Sum(item => item.GetTotalNetPrice(priceIncludedTax));

                cart.SubtotalNet = Math.Round(subtotalNet, 2);
                cart.Subtotal = cart.SubtotalNet;

                // Apply discount to net amount
                decimal totalAfterDiscountNet = subtotalNet - cart.DiscountAmount;
                cart.TotalPriceAfterDiscount = Math.Round(totalAfterDiscountNet, 2);

                // Calculate VAT on discounted net amount
                decimal totalVAT = 0;
                decimal discountRatio = subtotalNet > 0 ? cart.DiscountAmount / subtotalNet : 0;

                foreach (var item in cart.CartItems.Where(e => !e.Deleted))
                {
                    decimal itemNetPrice = item.GetTotalNetPrice(priceIncludedTax);
                    decimal itemNetAfterDiscount = itemNetPrice * (1 - discountRatio);
                    decimal itemVAT = itemNetAfterDiscount.CalculateTaxFromPriceWithoutTax((double)item.TaxPercentage);
                    totalVAT += itemVAT;
                }

                cart.VAT = Math.Round(totalVAT, 2);
                cart.GrandTotal = Math.Round(cart.TotalPriceAfterDiscount + cart.VAT, 2);
            }
        }

        #endregion

        public async Task<(bool isAvailable, string message)> CheckStockAvailabilityAsync(int productId, int? combinationId, int requestedQuantity, string? language = null)
        {
            int availableStock;
            language = string.IsNullOrEmpty(language) ? "en" : language.ToLower();

            var product = await _UoW.ProductRepository
                .GetQuery()
                .Where(p => p.Id == productId)
                .Select(p => new { Name = language == "ar" ? p.ArName : p.EnName })
                .FirstOrDefaultAsync();

            string productName = product?.Name ?? "";

            string outOfStockMessage = language == "ar"
                ? $"المنتج {productName} غير متوفر في المخزون"
                : $"Product {productName} is out of stock";

            string combinationOutOfStockMessage = language == "ar"
                ? $"تركيبة المنتج {productName} المحددة غير متوفرة في المخزون"
                : $"Selected product combination for {productName} is out of stock";

            string availableQuantityMessage = language == "ar"
                ? "الكمية المتاحة هي {0} للمنتج {1}"
                : "Available quantity is {0} for {1}";

            string stockAvailableMessage = language == "ar"
                ? "المنتج متوفر في المخزون"
                : "Stock available";

            if (combinationId.HasValue)
            {
                availableStock = await _UoW.WarehouseStockRepository
                    .GetQuery()
                    .Where(ws => ws.ProductAttributeCombinationId == combinationId)
                    .SumAsync(ws => ws.AvailableQuantity);

                if (availableStock == 0)
                    return (false, combinationOutOfStockMessage);
                if (availableStock < requestedQuantity)
                    return (false, string.Format(availableQuantityMessage, availableStock, productName));
            }
            else
            {
                availableStock = await _UoW.WarehouseStockRepository
                    .GetQuery()
                    .Where(ws => ws.ProductId == productId && ws.ProductAttributeCombinationId == null)
                    .SumAsync(ws => ws.AvailableQuantity);

                if (availableStock == 0)
                    return (false, outOfStockMessage);
                if (availableStock < requestedQuantity)
                    return (false, string.Format(availableQuantityMessage, availableStock, productName));
            }

            return (true, stockAvailableMessage);
        }

        #endregion


        #region My Cart

        public async Task<CartProductVM> GetMyCart(string userId, string? language = null)
        {

            var cartProductVM = await _UoW.CartRepository.GetQuery()
                .Where(c => c.UserId == userId && !c.Deleted && !c.MovedToCart)
                .ProjectTo<CartProductVM>(_mapper.ConfigurationProvider, new { language })
                .FirstOrDefaultAsync();

            if (cartProductVM == null || !cartProductVM.Items.Any())
                return new CartProductVM();

            return cartProductVM ?? new CartProductVM();
        }

        public async Task<Cart> GetByIdAndClient(int cartId, string userId)
        {
            var result = await _UoW.CartRepository.GetQuery()
                .Where(c => c.Id == cartId && c.UserId == userId && !c.Deleted && !c.MovedToCart)
                .Include(c => c.AppliedCoupon)
                .Include(c => c.CartItems).ThenInclude(e => e.Product.ProductCategories)
                .FirstOrDefaultAsync();
            return result;
        }

        public async Task<int> GetCartCount()
        {
            var currentUserId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            var cart = await _UoW.CartItemRepository.GetQuery().Where(e => e.Cart.UserId == currentUserId && !e.Deleted && !e.Cart.Deleted && !e.Cart.MovedToCart).CountAsync();
            return cart;
        }

        public async Task<ResponseModel> PlusAsync(int cartItemId)
        {
            var priceIncludedTax = await _configurationService.AddTaxToProduct();

            CartItem? cartItem = await GetCartItem(cartItemId);
            if (cartItem != null)
            {
                cartItem.Quantity += 1;
                cartItem.UpdatedOnUtc = DateTime.UtcNow;
                _UoW.CartItemRepository.Update(cartItem);
                Cart? cart = await GetCartWithAppliedCoupon(cartItem);

                var product = await GetProductWithDetailsAsync(cartItem.ProductId);
                if (product != null)
                {
                    cartItem.NotReturnable = product.NotReturnable;
                    cartItem.AllowCustomerReviews = product.AllowCustomerReviews;
                    var cartItemAttributes = cartItem.CartItemAttributes?.Select(a => a.ProductAttributeValueId).ToList();

                    var (totalPrice, attributes, combinationId, variantId) = await CalculateTotalPriceAndAttributesAsync(product, cartItemAttributes, true);

                    var (isAvailable, stockMessage) = await CheckStockAvailabilityAsync(product.Id, combinationId, cartItem.Quantity);

                    if (!isAvailable)
                    {
                        return new ResponseModel { Succeeded = false, Msg = stockMessage };
                    }

                    UpdateCartItemPrices(cartItem, totalPrice, product.TaxCategory.Rate, priceIncludedTax);
                }

                await RecalculateCartTotalsAsync(cart, priceIncludedTax);

                _UoW.CartItemRepository.Update(cartItem);

                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    return new ResponseModel
                    {
                        Succeeded = true,
                        Msg = "Item quantity updated successfully."
                    };
                }
            }

            return new ResponseModel
            {
                Succeeded = false,
                Msg = "Failed to update item quantity."
            };
        }

        public async Task<bool> MinusAsync(int cartItemId)
        {
            var priceIncludedTax = await _configurationService.AddTaxToProduct();

            CartItem? cartItem = await GetCartItem(cartItemId);
            if (cartItem != null)
            {
                if (cartItem.Quantity > 1)
                {
                    cartItem.Quantity -= 1;
                }
                else
                {
                    cartItem.Deleted = true;
                }
                cartItem.UpdatedOnUtc = DateTime.UtcNow;
                _UoW.CartItemRepository.Update(cartItem);

                Cart? cart = await GetCartWithAppliedCoupon(cartItem);

                var product = await GetProductWithDetailsAsync(cartItem.ProductId);
                if (product != null)
                {
                    var cartItemAttributes = cartItem.CartItemAttributes?.Select(a => a.ProductAttributeValueId).ToList();

                    var (totalPrice, attributes, combinationId, variantId) = await CalculateTotalPriceAndAttributesAsync(product, cartItemAttributes, true);

                    var (isAvailable, stockMessage) = await CheckStockAvailabilityAsync(product.Id, combinationId, cartItem.Quantity);

                    if (!isAvailable)
                        return false;
                    UpdateCartItemPrices(cartItem, totalPrice, product.TaxCategory.Rate, priceIncludedTax);
                }

                await RecalculateCartTotalsAsync(cart, priceIncludedTax);

                return await _UoW.SaveChangesAsync(isTransaction: false) > 0;
            }
            return false;
        }

        public async Task<bool> RemoveAsync(int cartItemId)
        {
            CartItem? cartItem = await GetCartItem(cartItemId);
            if (cartItem != null)
            {
                cartItem.Deleted = true;
                _UoW.CartItemRepository.Update(cartItem);

                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                }

                Cart? cart = await GetCartWithAppliedCoupon(cartItem);

                var priceIncludedTax = await _configurationService.AddTaxToProduct();

                await RecalculateCartTotalsAsync(cart, priceIncludedTax);

                return await _UoW.SaveChangesAsync(isTransaction: false) > 0;
            }
            return true;
        }

        private async Task<Cart?> GetCart(CartItem cartItem)
        {
            return await _UoW.CartRepository.GetQuery().Where(c => c.Id == cartItem.CartId).Include(e => e.CartItems).FirstOrDefaultAsync();
        }
        private async Task<CartItem?> GetCartItem(int cartItemId)
        {
            return await _UoW.CartItemRepository.GetQuery().Where(e => e.Id == cartItemId && !e.Deleted).Include(e => e.CartItemAttributes).FirstOrDefaultAsync();
        }
        private async Task<Cart> GetCartWithAppliedCoupon(CartItem cartItem)
        {
            var cart = await _UoW.CartRepository.GetQuery()
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.Id == cartItem.CartId);

            if (cart != null)
            {
                cart.CartItems = cart.CartItems?.Where(ci => !ci.Deleted).ToList();
            }

            return cart;
        }

        #endregion

        public async Task<Cart?> GetCartByUserIdAsync(string userId)
        {
            return await _UoW.CartRepository.GetQuery().FirstOrDefaultAsync(c => c.UserId == userId && !c.Deleted);
        }

        public async Task<bool> DeleteInactiveCartsAsync()
        {
            try
            {
                var cleanupInteval = await _configurationService.ReturnCartCleanupIntervalAsync();

                var oneHourAgo = DateTime.UtcNow.AddHours(-cleanupInteval);

                var inactiveCarts = await _UoW.CartRepository.GetQuery()
                    .Where(c => !c.Deleted && c.UpdatedOnUtc < oneHourAgo)
                    .ToListAsync();

                if (!inactiveCarts.Any())
                {
                    return true;
                }

                // Mark carts as deleted
                foreach (var cart in inactiveCarts)
                {
                    cart.Deleted = true;
                    cart.UpdatedOnUtc = DateTime.UtcNow; ;
                }

                _UoW.CartRepository.UpdateRange(inactiveCarts);

                // Save changes
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.DeleteSuccess));
                    return true;
                }
                else
                {
                    PushLog(Message(CommandResultType.DeleteFailed));
                    return false;
                }
            }
            catch (Exception ex)
            {
                PushLog(Message(CommandResultType.DeleteFailed));
                return false;
            }
        }

    }
}