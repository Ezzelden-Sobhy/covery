using Application.DTO.Order;
using Application.Helper;
using Application.Service.Implementation.Base;
using Application.Service.Implementation.PaymentStrategy;
using Application.Service.Interface;
using Application.Service.Interface.PaymentStrategy;
using Application.ViewModels;
using Application.ViewModels.Order;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Cart;
using Domain.Models.NotificationHandlerVM;
using Domain.Models.Order;
using Domain.Models.Paymob;
using Domain.Models.Warehouse;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Application.Service.Implementation
{
    public class OrderService : ServiceBase<Order>, IOrderService
    {
        private readonly UnitOfWork _UoW;
        private readonly ICartService _cartService;
        private readonly IUserAddressService _userAddressService;
        private readonly IMapper _mapper;
        private readonly IOdooService _odooService;
        private readonly IConfigurationService _configurationService;
        private readonly IApplayFreeShippingService _applayFreeShippingService;
        private readonly IPaymentStrategyFactory _paymentStrategyFactory;
        private readonly ILogService _logService;
        public OrderService(UnitOfWork uow, ICartService cartService,
            IMapper mapper, IUserAddressService userAddressService, IOdooService odooService, IConfigurationService configurationService, IApplayFreeShippingService applayFreeShippingService, IPaymentStrategyFactory paymentStrategyFactory, ILogService logService)
        {
            _UoW = uow;
            _cartService = cartService;
            _mapper = mapper;
            _userAddressService = userAddressService;
            _odooService = odooService;
            _configurationService = configurationService;
            _applayFreeShippingService = applayFreeShippingService;
            _paymentStrategyFactory = paymentStrategyFactory;
            _logService = logService;
        }


        #region Create Order From Cart

        public async Task<ResponseModel> CreateOrderFromCartAsync(string userId, int cartId)
        {
            try
            {
                await CheckOrderSubmittedAsync(userId);

                Cart? cart = await GetCartAsync(userId, cartId);

                if (cart == null || !cart.CartItems.Any())
                    return new ResponseModel { Result = ResponseStatus.Failed.ToString(), Msg = "Cart is empty." };

                foreach (var cartItem in cart.CartItems)
                {
                    var (isAvailable, stockMessage) = await _cartService.CheckStockAvailabilityAsync(cartItem.ProductId,
                        cartItem.ProductAttributeCombinationId, cartItem.Quantity);

                    if (!isAvailable)
                        return new ResponseModel { Result = ResponseStatus.Failed.ToString(), Msg = stockMessage };
                }

                var order = new Order
                {
                    CreatedById = userId,
                    OrderStatus = OrderStatus.Submitted,
                    PaymentStatus = PaymentStatus.NotPaid,
                    CreatedOnUtc = DateTime.UtcNow,
                    UpdatedOnUtc = DateTime.UtcNow,

                    Subtotal = cart.Subtotal,
                    SubtotalNet = cart.SubtotalNet,
                    TotalPriceAfterDiscount = cart.TotalPriceAfterDiscount,
                    VAT = cart.VAT,
                    GrandTotal = cart.GrandTotal,

                    AppliedCouponId = cart.AppliedCouponId,
                    AppliedCoupon = cart.AppliedCoupon,
                    DiscountAmount = cart.DiscountAmount,

                    OrderItems = new List<OrderItem>(),
                    OrderTransactions = new List<OrderTransaction>()
                };
                await _applayFreeShippingService.ApplyFreeShippingLogicAsync(order, 0);

                foreach (var cartItem in cart.CartItems)
                {
                    var orderItem = new OrderItem
                    {
                        VariantId = cartItem.VariantId,
                        ProductId = cartItem.ProductId,
                        ProductAttributeCombinationId = cartItem.ProductAttributeCombinationId,
                        Quantity = cartItem.Quantity,
                        Price = cartItem.Price,
                        Tax = cartItem.Tax,
                        TaxPercentage = cartItem.TaxPercentage,
                        TotalItemPrice = cartItem.TotalItemPrice,
                        NotReturnable = cartItem.NotReturnable,
                        AllowCustomerReviews = cartItem.AllowCustomerReviews,
                        Returned = 0,
                        PendingReturnable = 0,
                        Returnable = cartItem.Quantity,
                        AllowToReturn = (cartItem.Quantity > 0),
                        AllQuantityReturned = false,
                    };

                    foreach (var cartItemAttr in cartItem.CartItemAttributes)
                    {
                        orderItem.OrderItemAttributes.Add(new OrderItemAttribute
                        {
                            ProductAttributeMappingId = cartItemAttr.ProductAttributeMappingId,
                            ProductAttributeValueId = cartItemAttr.ProductAttributeValueId
                        });
                    }

                    order.OrderItems.Add(orderItem);
                }

                cart.MovedToCart = true;
                cart.UpdatedOnUtc = DateTime.UtcNow;
                _UoW.CartRepository.Update(cart);

                await _UoW.OrderRepository.AddAsync(order);

                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    return new ResponseModel
                    {
                        Result = ResponseStatus.Success.ToString(),
                        Msg = "Order created successfully.",
                        Data = order.Id
                    };
                }
                else
                {
                    return new ResponseModel
                    { Result = ResponseStatus.Failed.ToString(), Msg = "Failed to create order." };
                }
            }
            catch (Exception ex)
            {
                return new ResponseModel
                { Result = ResponseStatus.Failed.ToString(), Msg = $"Error creating order: {ex.Message}" };
            }
        }

        private async Task<Cart?> GetCartAsync(string userId, int cartId)
        {
            return await _UoW.CartRepository.GetQuery()
                .Include(c => c.CartItems.Where(e => !e.Deleted))
                .ThenInclude(ci => ci.Product)
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.CartItemAttributes)
                .Include(c => c.AppliedCoupon)
                .FirstOrDefaultAsync(c => c.UserId == userId && c.Id == cartId && !c.Deleted && !c.MovedToCart);
        }

        public async Task<OrderDto> GetOrderAsync(string userId, string? language = null)
        {
            var result = await _UoW.OrderRepository.GetQuery()
                .Where(c => c.CreatedById == userId && c.OrderStatus == OrderStatus.Submitted && !c.Deleted)
                .ProjectTo<OrderDto>(_mapper.ConfigurationProvider, new { language })
                .FirstOrDefaultAsync();

            if (result == null || !result.Items.Any())
                return new OrderDto();

            return result;
        }

        public async Task<List<Order>> CheckOrderSubmittedAsync(string userId)
        {
            var submittedOrders = await _UoW.OrderRepository.GetQuery()
                .Where(c => c.CreatedById == userId && c.OrderStatus == OrderStatus.Submitted && !c.Deleted)
                .ToListAsync();

            if (!submittedOrders.Any())
                return submittedOrders;
            submittedOrders.ForEach(c => c.Deleted = true);

            _UoW.OrderRepository.UpdateRange(submittedOrders);
            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
            {
                return submittedOrders;
            }

            return submittedOrders;
        }

        #endregion

        #region Confirm Order


        public async Task<ResponseModel> ConfirmOrderAsync(int orderId, int addressId, PaymentType paymentType,
            string language, string userId)
        {
            try
            {
                var order = await _UoW.OrderRepository.GetQuery()
                    .Include(o => o.OrderItems)
                    .Include(o => o.CreatedBy)
                    .FirstOrDefaultAsync(o =>
                        o.Id == orderId && o.CreatedById == userId && o.OrderStatus == OrderStatus.Submitted);

                if (order == null)
                    return new ResponseModel { Result = ResponseStatus.Failed.ToString(), Msg = "Order not found." };

                var address = await _userAddressService.GetAddressAsync(addressId);
                if (address == null)
                    return new ResponseModel { Result = ResponseStatus.Failed.ToString(), Msg = "Address not found." };

                foreach (var orderItem in order.OrderItems)
                {
                    var (isAvailable, stockMessage) = await _cartService.CheckStockAvailabilityAsync(
                        orderItem.ProductId, orderItem.ProductAttributeCombinationId, orderItem.Quantity, language);
                    if (!isAvailable)
                        return new ResponseModel { Result = ResponseStatus.Failed.ToString(), Msg = stockMessage };
                }

                UpdateOrderDetails(addressId, order, address, paymentType);

                _UoW.OrderRepository.Update(order);
                await _UoW.SaveChangesAsync(isTransaction: false);

                var paymentStrategy = _paymentStrategyFactory.GetPaymentStrategy(paymentType);
                ResponseModel? paymentResult = await paymentStrategy.ProcessPaymentAsync(order);


                if (paymentResult.Result != ResponseStatus.Success.ToString())
                    return paymentResult;
                if (!string.IsNullOrEmpty(paymentResult.Link))
                    return paymentResult;

                // For Cash or zero-amount — complete immediately 
                var transaction = AddOrderTransaction(order, paymentResult);
                order.OrderTransactions.Add(transaction);

                await UpdateWarehouseStockQuantitiesAsync(order.OrderItems, false);

                _UoW.OrderRepository.Update(order);

                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    if (order.CreatedById is not null)
                        await _odooService.SendCustomerOrEditToOdoo(order.CreatedById, address.StateId ?? 0);

                    await _odooService.SendOrderToOdoo(order.Id);

                    return new ResponseModel
                    {
                        Result = ResponseStatus.Success.ToString(),
                        Msg = "Order confirmed successfully.",
                        Data = order.Id
                    };
                }
                else
                {
                    return new ResponseModel
                    { Result = ResponseStatus.Failed.ToString(), Msg = "Failed to confirm order." };
                }
            }
            catch (Exception ex)
            {
                return new ResponseModel
                { Result = ResponseStatus.Failed.ToString(), Msg = $"Error confirming order: {ex.Message}" };
            }
        }

        private static void UpdateOrderDetails(int addressId, Order? order, UserAddress? address,
            PaymentType paymentType)
        {
            order.UserAddressId = addressId;
            order.GuestMobile = address?.MobileNumber ?? null;
            order.OrderStatus = OrderStatus.Pending;
            order.Email = address?.Email ?? null;
            order.PaymentType = paymentType;
            order.GrandTotal -= order.DeliveryPrice;
            order.DeliveryPrice = (decimal)(address?.City?.DeliveryCharge ?? 0);
            order.GrandTotal += order.DeliveryPrice;
            order.UpdatedOnUtc = DateTime.UtcNow;
        }

        private static OrderTransaction AddOrderTransaction(Order? order, ResponseModel paymentResult)
        {
            return new OrderTransaction
            {
                OrderId = order.Id,
                UserId = order.CreatedById,
                Message = paymentResult.Msg
            };
        }
        public async Task<bool> ProcessSuccessfulPayment(Order order, PaymobCallback callback)
        {
            order.OrderStatus = OrderStatus.Confirmed;
            order.PaymentStatus = PaymentStatus.Paid;
            order.UpdatedOnUtc = DateTime.UtcNow;

            // Add transaction record
            var transaction = new OrderTransaction
            {
                OrderId = order.Id,
                UserId = order.CreatedById,
                Message = $"Payment successful - Transaction ID: {callback?.obj?.id}"
            };
            order.OrderTransactions.Add(transaction);

            // Update stock
            await UpdateWarehouseStockQuantitiesAsync(order.OrderItems, false);

            _UoW.OrderRepository.Update(order);

            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
            {
                try
                {
                    if (order.CreatedById != null)
                    {
                        await _odooService.SendCustomerOrEditToOdoo(order.CreatedById, order.UserAddress?.StateId ?? 0);
                    }
                    await _odooService.SendOrderToOdoo(order.Id);
                }
                catch (Exception ex)
                {
                    await _logService.AddLogAsync(new LogAddViewModel()
                    {
                        ApplicationUserId = order.CreatedById,
                        Table = "PaymentCallback",
                        Action = "OdooIntegration",
                        Details = $"Odoo integration failed for order {order.Id}: {ex.Message}",
                    });
                }
                return true;
            }
            return false;
        }
        public async Task ProcessFailedPayment(Order order, PaymobCallback callback)
        {
            order.OrderStatus = OrderStatus.Canceled;
            order.PaymentStatus = PaymentStatus.NotPaid;
            order.UpdatedOnUtc = DateTime.UtcNow;

            var transaction = new OrderTransaction
            {
                OrderId = order.Id,
                UserId = order.CreatedById,
                Message = $"Payment failed - Transaction ID: {callback.obj.id}"
            };
            order.OrderTransactions.Add(transaction);

            _UoW.OrderRepository.Update(order);
            await _UoW.SaveChangesAsync(isTransaction: false);

        }
        public async Task<Order?> GetOrderForCallback(int orderId)
        {
            return await _UoW.OrderRepository.GetQuery()
                .Include(o => o.OrderItems)
                .Include(o => o.UserAddress)
                .Include(o => o.CreatedBy)
                .ThenInclude(o => o.UserInfo)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        #endregion

        #region Add Address To Order

        public async Task<ServiceResult> AddAddressToOrderAsync(int orderId, int userAddressId, string userId)
        {
            var order = await GetUserOrderAsync(userId, orderId);
            if (order == null)
                return ServiceResult.Failure("Order not found.");


            var userAddress = await _userAddressService.GetAddressAsync(userAddressId);
            if (userAddress == null)
                return ServiceResult.Failure("User address not found.");


            order.UserAddressId = userAddressId;
            order.UserAddress = userAddress;
            order.GuestMobile = userAddress?.MobileNumber ?? null;
            order.Email = userAddress?.Email ?? null;

            decimal originalDeliveryCharge = 0;

            if (userAddress.City != null)
                originalDeliveryCharge = (decimal)(userAddress?.City?.DeliveryCharge ?? 0);

            await _applayFreeShippingService.ApplyFreeShippingLogicAsync(order, originalDeliveryCharge);

            var priceIncludedTax = await _configurationService.AddTaxToProduct();
            if (priceIncludedTax)
                order.GrandTotal = order.TotalPriceAfterDiscount + order.DeliveryPrice;
            else
                order.GrandTotal = order.TotalPriceAfterDiscount + order.VAT + order.DeliveryPrice;

            _UoW.OrderRepository.Update(order);
            await _UoW.SaveChangesAsync(isTransaction: false);
            return ServiceResult.Success("Address added successfully.");
        }

        public async Task<Order?> GetUserOrderAsync(string userId, int orderId)
        {
            return await _UoW.OrderRepository.GetQuery().Where(o =>
                    o.CreatedById == userId && o.Id == orderId && !o.Deleted && o.OrderStatus == OrderStatus.Submitted)
                .FirstOrDefaultAsync();
        }

        public async Task<Order> GetByIdAndClient(int orderId, string userId)
        {
            var result = await _UoW.OrderRepository.GetQuery()
                .Where(c => c.Id == orderId && c.CreatedById == userId && !c.Deleted)
                .Include(c => c.AppliedCoupon)
                .Include(c => c.OrderItems).ThenInclude(e => e.Product.ProductCategories)
                .FirstOrDefaultAsync();
            return result;
        }

        #endregion

        #region GetMyOrders

        public async Task<IEnumerable<UserOrdersVM>> GetMyOrdersAsync(string userId, string? language = null)
        {
            var returnOrderDuration = await _configurationService.ReturnOrderDurationAsync();
            var result = await _UoW.OrderRepository.GetQuery()
                .Where(c => c.CreatedById == userId && c.OrderStatus != OrderStatus.Submitted && !c.Deleted)
                .OrderByDescending(e => e.CreatedOnUtc)
                .ProjectTo<UserOrdersVM>(_mapper.ConfigurationProvider, new { language, returnOrderDuration })
                .ToListAsync();

            if (!result.Any())
                return Enumerable.Empty<UserOrdersVM>();


            return result;
        }

        public async Task UpdateByOdooIdAndOdooCancelStatus(string odooOrderId, bool cancelStatus)
        {
            var order = await _UoW.OrderRepository.GetQuery().Where(o =>
                    o.OdooOrderId == odooOrderId && !o.Deleted)
                .FirstOrDefaultAsync();
            if (order != null)
            {
                order.CancelStatus = cancelStatus;
                _UoW.OrderRepository.Update(order);
                await _UoW.SaveChangesAsync(isTransaction: false);
            }
        }

        #endregion


        #region Dahsboard

        public async Task<JqueryDataTablesPagedResults<OrderDataTable>> GetDataTableAsync(
            JqueryDataTablesParameters table, OrderFilterVM? filterVM)
        {
            string searchQuery = table.Search.Value?.ToLower();

            var result = await _UoW.OrderRepository.GetDataTableProjectionAsync<OrderDataTable>(
                query: query =>
                {
                    query = query.Where(e => !e.Deleted && e.OrderStatus != OrderStatus.Submitted);
                    query = ApplySearchFilter(query, searchQuery);
                    if (filterVM != null)
                    {
                        query = ApplyCustomFilters(query, filterVM);
                    }

                    return query.OrderByDescending(e => e.Id);
                },
                table: table,
                config: _mapper.ConfigurationProvider
            );

            return result;
        }

        private IQueryable<Order> ApplySearchFilter(IQueryable<Order> query, string searchQuery)
        {
            if (string.IsNullOrWhiteSpace(searchQuery))
                return query;

            return query.Where(e =>
                (e.CreatedBy != null && e.CreatedBy.UserInfo.FullName.ToLower().Contains(searchQuery)) ||
                (e.CreatedBy != null && e.CreatedBy.UserInfo.Mobile.ToLower().Contains(searchQuery)) ||
                (e.UserAddress != null && e.UserAddress.Area.ToLower().Contains(searchQuery)) ||
                (e.UserAddress != null && e.UserAddress.Building.ToLower().Contains(searchQuery)) ||
                (e.OrderStatus != null && e.OrderStatus.ToString().ToLower().Contains(searchQuery)) ||
                (e.PaymentType != null && e.PaymentType.ToString().ToLower().Contains(searchQuery))
            );
        }

        private IQueryable<Order> ApplyCustomFilters(IQueryable<Order> query, OrderFilterVM filterVM)
        {
            if (filterVM == null)
                return query;

            if (filterVM.OrderStatus != null)
            {
                query = query.Where(e => e.OrderStatus == filterVM.OrderStatus);
            }

            if (filterVM.PaymentType != null)
            {
                query = query.Where(e => e.PaymentType == filterVM.PaymentType);
            }

            if (filterVM.PaymentStatus != null)
            {
                query = query.Where(e => e.PaymentStatus == filterVM.PaymentStatus);
            }

            return query;
        }

        public async Task<OrderVM> GetOrderDetailsAsync(int Id, string language, string? userId = null)
        {
            var result = await _UoW.OrderRepository.GetQuery()
                .Where(c => c.Id == Id && (userId == null || c.CreatedById == userId) && c.OrderStatus != OrderStatus.Submitted && !c.Deleted)
                .Include(e => e.UserAddress)
                .ThenInclude(e => e.City)
                .ThenInclude(e => e.State)
                .ProjectTo<OrderVM>(_mapper.ConfigurationProvider, new { language })
                .FirstOrDefaultAsync();

            if (result == null || !result.Items.Any())
                return new OrderVM();

            return result;

        }

        public async Task<OrderVM> GetOrderDetailsForReturnAsync(int Id, string language, string? userId = null)
        {
            var returnOrderDuration = await _configurationService.ReturnOrderDurationAsync();

            var result = await _UoW.OrderRepository.GetQuery()
                .Where(c => c.Id == Id && c.OrderItems.Any(d => !d.NotReturnable) && (userId == null || c.CreatedById == userId) && c.OrderStatus != OrderStatus.Submitted && !c.Deleted)
                .Include(e => e.UserAddress)
                .ThenInclude(e => e.City)
                .ThenInclude(e => e.State)
                .ProjectTo<OrderVM>(_mapper.ConfigurationProvider, new { language })
                .FirstOrDefaultAsync();

            var date = DateTime.UtcNow;
            if (result == null || (returnOrderDuration > 0 && result.CreatedOnUtc.AddDays(returnOrderDuration) < date) || !result.Items.Any())
                return new OrderVM();

            return result;

        }

        [HttpPost]
        public async Task<bool> UpdateStatusAsync(int orderId, string? userId, OrderStatus orderStatus)
        {
            try
            {
                var order = await _UoW.OrderRepository.GetQuery()
                    .Include(o => o.OrderItems)
                    .FirstOrDefaultAsync(o => o.Id == orderId);
                if (order == null)
                {
                    throw new Exception("order not found");
                }

                if (orderStatus == OrderStatus.Canceled)
                {
                    await UpdateWarehouseStockQuantitiesAsync(order.OrderItems, true);

                    //cancel order in odoo
                    if (order.OdooOrderId != null)
                    {
                        order.CancelStatus = await _odooService.CancelOrderInOdoo(order.OdooOrderId);
                    }
                }

                var previousStatus = order.OrderStatus;
                order.OrderStatus = orderStatus;
                order.UpdatedOnUtc = DateTime.UtcNow;

                var transaction = new OrderTransaction
                {
                    UserId = userId,
                    OrderId = orderId,
                    Message = $"Order status changed from {previousStatus} to {orderStatus}",
                    CreatedOnUtc = DateTime.UtcNow
                };
                await _UoW.OrderTransactionRepository.AddAsync(transaction);

                _UoW.OrderRepository.Update(order);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    return true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return false;
        }


        private async Task UpdateWarehouseStockQuantitiesAsync(ICollection<OrderItem> orderItems, bool isRestore)
        {
            foreach (var item in orderItems)
            {
                var warehouseStock = await _UoW.WarehouseStockRepository.GetQuery()
                    .FirstOrDefaultAsync(ws => (item.ProductAttributeCombinationId.HasValue
                        ? ws.ProductAttributeCombinationId == item.ProductAttributeCombinationId
                          && ws.ProductId == item.ProductId
                        : ws.ProductId == item.ProductId));

                if (warehouseStock != null)
                {
                    var originalAvailable = warehouseStock.AvailableQuantity;
                    var originalSaved = warehouseStock.SavedQuantity;

                    if (isRestore)
                    {
                        warehouseStock.AvailableQuantity += item.Quantity;
                        warehouseStock.SavedQuantity -= item.Quantity;
                    }
                    else
                    {
                        warehouseStock.AvailableQuantity -= item.Quantity;
                        warehouseStock.SavedQuantity += item.Quantity;
                    }

                    var action = isRestore ? "RESTORED" : "RESERVED";
                    var message =
                        $"{item.Quantity} units {action} for order {item.OrderId} (Warehouse {warehouseStock.WarehouseId})" +
                        $"Available: {originalAvailable} → {warehouseStock.AvailableQuantity}\n" +
                        $"Saved: {originalSaved} → {warehouseStock.SavedQuantity}";

                    var transaction = new WarehouseTransaction
                    {
                        WarehouseId = warehouseStock.WarehouseId,
                        ProductId = item.ProductId,
                        ProductAttributeCombinationId = item.ProductAttributeCombinationId,
                        Message = message,
                        CreatedOnUtc = DateTime.UtcNow
                    };

                    _UoW.WarehouseStockRepository.Update(warehouseStock);
                    await _UoW.WarehouseTransactionRepository.AddAsync(transaction);
                }
            }

            await _UoW.SaveChangesAsync(isTransaction: false);
        }

        #endregion

    }
}