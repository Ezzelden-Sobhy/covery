using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Data.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Domain.Models.Coupon;
using Application.ViewModels.Coupon;
using Domain.Models;
using Application.Service.Implementation.CouponStrategy;
using Domain.Models.Order;

namespace Application.Service.Implementation
{
    public class CouponCodeService : ServiceBase<CouponCode>, ICouponCodeService
    {
        private readonly IMapper _mapper;
        private readonly IErrorMessageService _errorMessageService;
        private readonly IConfigurationService _configurationService;
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly UnitOfWork _UoW;
        public CouponCodeService(IMapper mapper, UnitOfWork uoW, IErrorMessageService errorMessageService, ICartService cartService, IConfigurationService configurationService, IOrderService orderService)
        {
            _mapper = mapper;
            _UoW = uoW;
            _errorMessageService = errorMessageService;
            _cartService = cartService;
            _configurationService = configurationService;
            _orderService = orderService;
        }

        #region Dashboard

        public async Task<IEnumerable<CouponCodeVM>?> GetAllAsync()
        {
            var result = await _UoW.CouponCodeRepository.GetProjectionAsync<CouponCodeVM>(config: _mapper.ConfigurationProvider,
                predicate: e => !e.Deleted, orderBy: e => e.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id));

            return result;
        }
        public async Task<CouponCodeVM?> GetAsync(int id)
        {
            return await _UoW.CouponCodeRepository.GetFirstProjectionAsync<CouponCodeVM>(config: _mapper.ConfigurationProvider, predicate: e => e.Id == id);
        }
        public async Task<bool> AddAsync(CouponCode model)
        {
            try
            {
                await _UoW.CouponCodeRepository.AddAsync(model);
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
        public async Task<bool> UpdateAsync(CouponCodeVM model)
        {

            try
            {
                var result = _mapper.Map<CouponCode>(model);
                _UoW.CouponCodeRepository.Update(result);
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
                var result = await _UoW.CouponCodeRepository.GetByIdAsync(id);
                if (result != null)
                {

                    result.Deleted = true;
                    _UoW.CouponCodeRepository.Update(result);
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
            return await _UoW.CouponCodeRepository.Any(e => e.Id == id);
        }
        #endregion

        #region  On Order
        public async Task<ResponseModel> ActivateCouponCode(string code, string userId, int orderId)
        {
            try
            {
                var order = await _orderService.GetByIdAndClient(orderId, userId);
                if (order == null)
                    return new ResponseModel
                    {
                        Succeeded = false,
                        Result = ResponseStatus.Failed.DisplayName(),
                        Msg = await _errorMessageService.GetErrorMessageByKeyAsync("order_not_exist", "ar") ?? "Order not found"
                    };

                var coupon = await GetCouponByCodeAsync(code);
                if (coupon == null)
                    return new ResponseModel
                    {
                        Succeeded = false,
                        Result = ResponseStatus.Failed.DisplayName(),
                        Msg = await _errorMessageService.GetErrorMessageByKeyAsync("coupon_does_not_exist_or_not_valid", "ar") ?? "Invalid coupon code"
                    };

                // Validate usage limits
                switch (coupon.LimitationType)
                {
                    case LimitationType.NTimesOnly:
                        if (coupon.TimesUsed >= coupon.Times)
                            return new ResponseModel
                            {
                                Succeeded = false,
                                Result = ResponseStatus.Failed.DisplayName(),
                                Msg = await _errorMessageService.GetErrorMessageByKeyAsync("coupon_usage_limit_exceeded", "ar") ?? "Coupon usage limit exceeded"
                            };
                        break;

                    case LimitationType.NTimesPerCustomer:
                        var timesPerCustomer = GetCouponPerClientCountAsync(userId, coupon.Id);
                        if (timesPerCustomer >= coupon.Times)
                            return new ResponseModel
                            {
                                Succeeded = false,
                                Result = ResponseStatus.Failed.DisplayName(),
                                Msg = await _errorMessageService.GetErrorMessageByKeyAsync("coupon_exceeded_max_times_of_use_for_this_client", "ar") ?? "Coupon usage limit exceeded for this customer"
                            };
                        break;

                    case LimitationType.Unlimited:
                    default:
                        break;
                }

                var priceIncludedTax = await _configurationService.AddTaxToProduct();

                order.AppliedCouponId = coupon.Id;
                order.AppliedCoupon = coupon;

                await RecalculateOrderTotalsAsync(order, priceIncludedTax);

                _UoW.OrderRepository.Update(order);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    await UpdateCouponUsageAsync(coupon);
                }

                return new ResponseModel
                {
                    Succeeded = true,
                    Result = ResponseStatus.Success.DisplayName(),
                    Msg = "Coupon applied successfully.",
                    Data = new { DiscountAmount = order.DiscountAmount, GrandTotal = order.GrandTotal }
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error applying coupon", ex);
            }
        }
        public async Task<ResponseModel> RemoveCouponCode(string userId, int orderId)
        {
            try
            {
                var order = await _orderService.GetByIdAndClient(orderId, userId);
                if (order == null)
                    return new ResponseModel
                    {
                        Succeeded = false,
                        Result = ResponseStatus.Failed.DisplayName(),
                        Msg = await _errorMessageService.GetErrorMessageByKeyAsync("order_not_exist", "ar") ?? "Order not found"
                    };

                if (!order.AppliedCouponId.HasValue)
                    return new ResponseModel
                    {
                        Succeeded = false,
                        Result = ResponseStatus.Failed.DisplayName(),
                        Msg = "No coupon applied to this order."
                    };

                var priceIncludedTax = await _configurationService.AddTaxToProduct();

                // Store coupon info before removing (in case we need to decrement usage)
                var appliedCoupon = order.AppliedCoupon;

                order.AppliedCouponId = null;
                order.AppliedCoupon = null;
                order.DiscountAmount = 0;

                await RecalculateOrderTotalsAsync(order, priceIncludedTax);

                _UoW.OrderRepository.Update(order);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));

                    // Optionally decrement coupon usage count
                    if (appliedCoupon != null)
                    {
                        await DecrementCouponUsageAsync(appliedCoupon);
                    }
                }

                return new ResponseModel
                {
                    Succeeded = true,
                    Result = ResponseStatus.Success.DisplayName(),
                    Msg = "Coupon removed successfully.",
                    Data = new
                    {
                        GrandTotal = order.GrandTotal,
                        Subtotal = order.Subtotal,
                        DiscountAmount = order.DiscountAmount,
                        TotalPriceAfterDiscount = order.TotalPriceAfterDiscount,
                        VAT = order.VAT
                    }
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error removing coupon", ex);
            }
        }
        public async Task RecalculateOrderTotalsAsync(Order order, bool priceIncludedTax)
        {
            if (priceIncludedTax)
            {
                decimal subtotalWithVAT = order.OrderItems.Where(e => !e.Deleted)
                    .Sum(item => item.Price * item.Quantity);

                order.Subtotal = Math.Round(subtotalWithVAT, 2);

                //decimal subtotalNet = order.OrderItems.Where(e => !e.Deleted)
                //    .Sum(item => item.GetTotalNetPrice(priceIncludedTax));

                //order.SubtotalNet = Math.Round(subtotalNet, 2);
                order.SubtotalNet = Math.Round(subtotalWithVAT, 2);

                decimal discountAmount = 0;

                // Calculate discount if coupon is applied
                if (order.AppliedCouponId.HasValue)
                {
                    if (order.AppliedCoupon == null)
                    {
                        order.AppliedCoupon = await _UoW.CouponCodeRepository.GetQuery()
                            .Include(c => c.CouponCodeWithCategories)
                            .Include(c => c.CouponCodeWithProducts)
                            .FirstOrDefaultAsync(c => c.Id == order.AppliedCouponId.Value);
                    }

                    if (order.AppliedCoupon != null)
                    {
                        var couponStrategyFactory = new CouponStrategyFactory();
                        var couponStrategy = couponStrategyFactory.GetStrategy(order.AppliedCoupon.CouponType);

                        discountAmount = couponStrategy.CalculateDiscountOnGrossAmount(order, order.AppliedCoupon, priceIncludedTax);

                        if (order.AppliedCoupon.UseMaxDiscount && discountAmount > order.AppliedCoupon.MaximumDiscountAmount)
                            discountAmount = order.AppliedCoupon.MaximumDiscountAmount ?? discountAmount;

                        order.DiscountAmount = Math.Round(discountAmount, 2);
                    }
                    else
                    {
                        order.AppliedCouponId = null;
                        order.DiscountAmount = 0;
                    }
                }
                else
                {
                    order.DiscountAmount = 0;
                }

                // Apply discount to the subtotal (VAT-inclusive amount)
                decimal totalAfterDiscount = order.Subtotal - order.DiscountAmount;
                order.TotalPriceAfterDiscount = Math.Round(totalAfterDiscount, 2);

                // Calculate VAT from the discounted amount
                decimal totalVAT = 0;
                decimal discountRatio = order.Subtotal > 0 ? order.DiscountAmount / order.Subtotal : 0;

                foreach (var item in order.OrderItems.Where(e => !e.Deleted))
                {
                    // Calculate item's share of discounted amount
                    decimal itemTotal = item.Price * item.Quantity;
                    decimal itemAfterDiscount = itemTotal * (1 - discountRatio);

                    // Extract VAT from the discounted price
                    decimal itemVAT = itemAfterDiscount.CalculateTaxFromPriceWithoutTax((double)item.TaxPercentage);
                    totalVAT += itemVAT;
                }

                order.VAT = Math.Round(totalVAT, 2);
                order.GrandTotal = Math.Round(order.TotalPriceAfterDiscount + order.DeliveryPrice, 2);
            }
            else
            {
                decimal subtotalNet = order.OrderItems.Where(e => !e.Deleted)
                    .Sum(item => item.GetTotalNetPrice(priceIncludedTax));

                order.SubtotalNet = Math.Round(subtotalNet, 2);
                order.Subtotal = order.SubtotalNet;

                decimal discountAmount = 0;

                // Calculate discount if coupon is applied
                if (order.AppliedCouponId.HasValue)
                {
                    if (order.AppliedCoupon == null)
                    {
                        order.AppliedCoupon = await _UoW.CouponCodeRepository.GetQuery()
                            .Include(c => c.CouponCodeWithCategories)
                            .Include(c => c.CouponCodeWithProducts)
                            .FirstOrDefaultAsync(c => c.Id == order.AppliedCouponId.Value);
                    }

                    if (order.AppliedCoupon != null)
                    {
                        var couponStrategyFactory = new CouponStrategyFactory();
                        var couponStrategy = couponStrategyFactory.GetStrategy(order.AppliedCoupon.CouponType);

                        discountAmount = couponStrategy.CalculateDiscount(order, order.AppliedCoupon, priceIncludedTax);

                        if (order.AppliedCoupon.UseMaxDiscount && discountAmount > order.AppliedCoupon.MaximumDiscountAmount)
                            discountAmount = order.AppliedCoupon.MaximumDiscountAmount ?? discountAmount;

                        order.DiscountAmount = Math.Round(discountAmount, 2);
                    }
                    else
                    {
                        order.AppliedCouponId = null;
                        order.DiscountAmount = 0;
                    }
                }
                else
                {
                    order.DiscountAmount = 0;
                }

                // Apply discount to net amount
                decimal totalAfterDiscountNet = subtotalNet - order.DiscountAmount;
                order.TotalPriceAfterDiscount = Math.Round(totalAfterDiscountNet, 2);

                // Calculate VAT on discounted net amount
                decimal totalVAT = 0;
                decimal discountRatio = subtotalNet > 0 ? order.DiscountAmount / subtotalNet : 0;

                foreach (var item in order.OrderItems.Where(e => !e.Deleted))
                {
                    decimal itemNetPrice = item.GetTotalNetPrice(priceIncludedTax);
                    decimal itemNetAfterDiscount = itemNetPrice * (1 - discountRatio);
                    decimal itemVAT = itemNetAfterDiscount.CalculateTaxFromPriceWithoutTax((double)item.TaxPercentage);
                    totalVAT += itemVAT;
                }

                order.VAT = Math.Round(totalVAT, 2);
                order.GrandTotal = Math.Round(order.TotalPriceAfterDiscount + order.VAT + order.DeliveryPrice, 2);
            }
        }
        
        private async Task<bool> UpdateCouponUsageAsync(CouponCode coupon)
        {
            coupon.TimesUsed++;
            _UoW.CouponCodeRepository.Update(coupon);
            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
            {
                PushLog(Message(CommandResultType.UpdateSuccess));
                return true;
            }
            return false;
        }
        private async Task<bool> DecrementCouponUsageAsync(CouponCode coupon)
        {
            if (coupon.TimesUsed > 0)
            {
                coupon.TimesUsed--;
                _UoW.CouponCodeRepository.Update(coupon);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true;
                }
            }
            return false;
        }

        #endregion
        public async Task<CouponCode?> GetCouponByCodeAsync(string code)
        {
            var today = Extantion.AddUtcTime().Date;

            return await _UoW.CouponCodeRepository.GetQuery().Include(e => e.CouponCodeWithCategories).Include(e => e.CouponCodeWithProducts)
                .Where(b => b.Code == code && !b.Deleted && b.Active
                      && today >= b.StartDate!.Value.Date && today <= b.EndDate!.Value.Date).FirstOrDefaultAsync();
        }

        private int GetCouponPerClientCountAsync(string userId, int couponCodeId)
        {
            return _UoW.CartRepository.GetQuery().Where(s => !s.Deleted && s.UserId == userId && s.AppliedCouponId == couponCodeId).AsQueryable().Count();
        }

        #region Web On Cart 


        //public async Task<ResponseModel> ActivateCouponCode(string code, string userId, int cartId)
        //{
        //    try
        //    {
        //        var cart = await _cartService.GetByIdAndClient(cartId, userId);
        //        if (cart == null)
        //            return new ResponseModel { Succeeded = false, Result = ResponseStatus.Failed.DisplayName(), Msg = await _errorMessageService.GetErrorMessageByKeyAsync("cart_not_exist", "ar") ?? "error" };

        //        var coupon = await GetCouponByCodeAsync(code);
        //        if (coupon == null)
        //            return new ResponseModel { Succeeded = false, Result = ResponseStatus.Failed.DisplayName(), Msg = await _errorMessageService.GetErrorMessageByKeyAsync("coupon_does_not_exist_or_not_valid", "ar") ?? "error" };

        //        switch (coupon.LimitationType)
        //        {
        //            case LimitationType.NTimesOnly:
        //                if (coupon.TimesUsed >= coupon.Times)
        //                    return new ResponseModel { Result = ResponseStatus.Failed.DisplayName(), Msg = await _errorMessageService.GetErrorMessageByKeyAsync("coupon_usage_limit_exceeded", "ar") ?? "error" };
        //                break;

        //            case LimitationType.NTimesPerCustomer:
        //                var timesPerCustomer = GetCouponPerClientCountAsync(userId, coupon.Id);
        //                if (timesPerCustomer >= coupon.Times)
        //                    return new ResponseModel { Result = ResponseStatus.Failed.DisplayName(), Msg = await _errorMessageService.GetErrorMessageByKeyAsync("coupon_exceeded_max_times_of_use_for_this_client", "ar") ?? "error" };
        //                break;

        //            case LimitationType.Unlimited:
        //            default:
        //                break;
        //        }

        //        var priceIncludedTax = await _configurationService.AddTaxToProduct();

        //        cart.AppliedCouponId = coupon.Id;
        //        cart.AppliedCoupon = coupon;

        //        await _cartService.RecalculateCartTotalsAsync(cart, priceIncludedTax);

        //        _UoW.CartRepository.Update(cart);
        //        if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
        //        {
        //            PushLog(Message(CommandResultType.UpdateSuccess));
        //        }
        //        await UpdateCouponUsageAsync(coupon);

        //        return new ResponseModel
        //        {
        //            Succeeded = true,
        //            Result = ResponseStatus.Success.DisplayName(),
        //            Msg = "Coupon applied successfully.",
        //            Data = new { DiscountAmount = cart.DiscountAmount, GrandTotal = cart.GrandTotal }
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error applying coupon", ex);
        //    }
        //}

        //public async Task<ResponseModel> RemoveCouponCode(string userId, int cartId)
        //{
        //    try
        //    {
        //        var cart = await _cartService.GetByIdAndClient(cartId, userId);
        //        if (cart == null)
        //            return new ResponseModel { Succeeded = false, Result = ResponseStatus.Failed.DisplayName(), Msg = await _errorMessageService.GetErrorMessageByKeyAsync("cart_not_exist", "ar") ?? "error" };

        //        if (cart.AppliedCoupon == null)
        //            return new ResponseModel { Succeeded = false, Result = ResponseStatus.Failed.DisplayName(), Msg = "No coupon applied to the cart." };

        //        // Decrease coupon usage
        //        var coupon = cart.AppliedCoupon;
        //        await DecreaseCouponUsageAsync(coupon);

        //        // Remove coupon from cart
        //        cart.AppliedCoupon = null;  // Clear the navigation property
        //        cart.AppliedCouponId = null;  // Clear the foreign key
        //        cart.DiscountAmount = 0;

        //        var priceIncludedTax = await _configurationService.AddTaxToProduct();

        //        // Recalculate cart totals after removing the coupon
        //        await _cartService.RecalculateCartTotalsAsync(cart, priceIncludedTax);

        //        _UoW.CartRepository.Update(cart);
        //        if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
        //        {
        //            PushLog(Message(CommandResultType.UpdateSuccess));
        //        }

        //        return new ResponseModel
        //        {
        //            Succeeded = true,
        //            Result = ResponseStatus.Success.DisplayName(),
        //            Msg = "Coupon removed successfully.",
        //            Data = new { GrandTotal = cart.GrandTotal }
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error removing coupon", ex);
        //    }
        //}

        #endregion

    }
}