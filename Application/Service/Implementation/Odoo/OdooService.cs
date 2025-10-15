using Amazon.SQS;
using Amazon.SQS.Model;
using Application.Service.Helpers;
using Application.Service.Interface;
using Application.ViewModels.Users;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.Service;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.AttributeCombination;
using Domain.Models.Category;
using Domain.Models.City;
using Domain.Models.ManageUser;
using Domain.Models.NotificationHandlerVM;
using Domain.Models.OdooVM;
using Domain.Models.OdooVM.ShippingMethods;
using Domain.Models.OdooVM.Transaction;
using Domain.Models.Order;
using Domain.Models.Order.Return;
using Domain.Models.Product;
using Domain.Models.ProductAttributes;
using Domain.Models.Warehouse;
using Hangfire;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Net;
using JsonSerializer = System.Text.Json.JsonSerializer;


namespace Application.Service.Implementation.Odoo
{
    public class OdooService : IOdooService
    {
        private readonly IMapper _mapper;
        private readonly ILogService _logService;
        private readonly IOdooTransactionService _odooTransaction;
        private readonly UnitOfWork _UoW;
        private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContext;


        public OdooService(IMapper mapper, UnitOfWork uoW, ILogService logService,
            IOdooTransactionService odooTransaction, IBackgroundJobClient backgroundJobClient, UserManager<ApplicationUser> userManager, IHttpContextAccessor httpContext)
        {
            _mapper = mapper;
            _UoW = uoW;
            _logService = logService;
            _odooTransaction = odooTransaction;
            _backgroundJobClient = backgroundJobClient;
            _userManager = userManager;
            _httpContext = httpContext;
        }


        public async Task SendSQS(string message, OperationType type)
        {
            try
            {
                using (AmazonSQSClient sqsClient = new AmazonSQSClient(Config.RegionEndpoint))
                {
                    SendMessageResponse responseSendMsg =
                        await sqsClient.SendMessageAsync(Config.GetSQSUrl(type), message);
                    await _logService.AddSQSLogAsync(new SQSNotification()
                    {
                        OperationType = type,
                        Status = Status.SubmittedToSQS,
                        Note = $"Success Push SQS  {message}",
                    });
                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;

                await _logService.AddSQSLogAsync(new SQSNotification()
                {
                    OperationType = type,
                    Status = Status.SubmittedToSQS,
                    Note = $"Error SQS  {msg}",
                });
            }
        }

        #region HttpClient

        private async Task<string?> OdooHttpClient(string url, HttpMethod method, string contentType,
            string? jsonString = null, string? token = null)
        {
            try
            {
                var handler = new HttpClientHandler

                {
                    // WARNING: skips ALL certificate checks
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };
                var client = new HttpClient(handler);
                var tokenLogin = (token != null) ? "/?token=" + token : null;
                var request = new HttpRequestMessage(method, $"https://{Config.OdooBaseUrl}{url}{tokenLogin}");
                var content = new StringContent(jsonString ?? "", null, contentType);
                request.Content = content;
                var response = await client.SendAsync(request);
                var res = await response.Content.ReadAsStringAsync();

                if (response is { IsSuccessStatusCode: true, StatusCode: HttpStatusCode.OK })
                {
                    return res;
                }


                Console.WriteLine("token is empty - failed to login to odoo");
                return res;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return null;
        }

        private async Task<(bool, byte[]?)> OdooHttpClientStream(string url, HttpMethod method, string contentType,
            string? jsonString = null, string? token = null)
        {
            try
            {
                var handler = new HttpClientHandler

                {
                    // WARNING: skips ALL certificate checks
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };
                var client = new HttpClient(handler);
                var tokenLogin = (token != null) ? "/?token=" + token : null;
                var request = new HttpRequestMessage(method, $"https://{Config.OdooBaseUrl}{url}{tokenLogin}");
                var content = new StringContent(jsonString ?? "", null, contentType);
                request.Content = content;
                var response = await client.SendAsync(request);
                var res = await response.Content.ReadAsByteArrayAsync();

                if (response is { IsSuccessStatusCode: true, StatusCode: HttpStatusCode.OK })
                {
                    return (true, res);
                }


                Console.WriteLine("token is empty - failed to login to odoo");
                return (false, res);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return (false, null);
        }


        public async Task<string?> Login()
        {
            try
            {
                var result = await OdooHttpClient("/api/login", HttpMethod.Get, "text/plain", null);
                if (result != null)
                {
                    var odooLoginResponse = JsonSerializer.Deserialize<OdooLoginResponse>(result);


                    if (odooLoginResponse != null)
                    {
                        return odooLoginResponse.Token;
                    }
                }
            }
            catch (Exception ex)
            {
            }

            return string.Empty;
        }


        public async Task<bool> CancelOrderInOdoo(string odooOrderId)
        {
            try
            {
                var token = await Login();
                if (token != null)
                {
                    var cancelOrderRequest = new OdooCancelOrderRequest
                    {
                        token = token,
                        order_id = odooOrderId
                    };
                    var result = await OdooHttpClient("/api/orders/cancel", HttpMethod.Post, "application/json",
                        JsonConvert.SerializeObject(cancelOrderRequest), token);
                    if (result != null)
                    {
                        var odooLoginResponse = JsonSerializer.Deserialize<OdooCancelOrderResponseData>(result);


                        if (odooLoginResponse != null)
                        {
                            return (odooLoginResponse.Data?.Id != null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }

            return false;
        }

        public async Task<(bool, int?, string?)> ReturnOrderInOdoo(string odooOrderId,
            List<ReturnOrderItem> returnOrderItems, List<OrderItem> orderItems)
        {
            try
            {
                var token = await Login();
                if (token != null)
                {
                    var items = orderItems.Select(e => new OdooReturnOrderProductRequest
                    {
                        product_id = (int)e.VariantId,
                        quantity = returnOrderItems.FirstOrDefault(d => d.OrderItemId == e.Id)!.QuantityRequested
                    }).ToList();
                    var cancelOrderRequest = new OdooReturnOrderRequest
                    {
                        token = token,
                        order_id = odooOrderId,
                        products = items
                    };
                    var result = await OdooHttpClient("/api/return", HttpMethod.Post, "application/json",
                        JsonConvert.SerializeObject(cancelOrderRequest), token);
                    if (result != null)
                    {
                        var odooLoginResponse = JsonSerializer.Deserialize<OdooReturnOrderResponseData>(result);


                        if (odooLoginResponse != null)
                        {
                            return (odooLoginResponse.Data?.CreditNoteId is > 0, odooLoginResponse.Data?.CreditNoteId,
                                odooLoginResponse.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, null, ex.Message);
            }

            return (false, null, "Failed to send to odoo");
        }

        public async Task<List<OdooProductAttributeVM>?> GetAttributesFromOdoo()
        {
            try
            {
                var token = await Login();
                if (token != null)
                {
                    var result = await OdooHttpClient("/api/attributes", HttpMethod.Get, "text/plain", null, token);
                    if (result != null)
                    {
                        var attributes = JsonSerializer.Deserialize<OdooProductAttributeResponse>(result);
                        return attributes?.Data?.Attributes;
                    }
                }

                return null;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return null;
        }


        public async Task<List<OdooProductVM>?> GetProductsFromOdoo()
        {
            try
            {
                var token = await Login();
                if (token != null)
                {
                    var result = await OdooHttpClient("/api/products", HttpMethod.Get, "text/plain", null, token);
                    if (result != null)
                    {
                        var attributes = JsonSerializer.Deserialize<OdooProductsResponse>(result);
                        return attributes?.Data?.Products;
                    }
                }

                return null;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return null;
        }


        public async Task<List<OdooShippingMethodVM>?> GetShippingMethodsFromOdoo()
        {
            try
            {
                var token = await Login();
                if (token != null)
                {
                    var result = await OdooHttpClient("/api/shipping-methods", HttpMethod.Get, "text/plain", null,
                        token);
                    if (result != null)
                    {
                        var attributes = JsonSerializer.Deserialize<OdooShippingMethodResponse>(result);
                        return attributes?.Data?.Methods;
                    }
                }

                return null;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return null;
        }

        public async Task<List<OdooCategoryVM>?> GetCategoriesFromOdoo()
        {
            try
            {
                var token = await Login();
                if (token != null)
                {
                    var result = await OdooHttpClient("/api/categories", HttpMethod.Get, "text/plain", null, token);
                    if (result != null)
                    {
                        var attributes = JsonSerializer.Deserialize<OdooCategoryResponse>(result);
                        return attributes?.Data?.Categories;
                    }
                }

                return null;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return null;
        }

        #endregion


        #region Create&Update

        public async Task<bool> UpdateProductsFromOdooInDB()
        {
            try
            {
                // 1) fetch DTOs
                var odooProductsVM = await GetProductsFromOdoo();
                if (odooProductsVM == null || !odooProductsVM.Any())
                    return false;

                return await PrepareProductsFromOdooInDb(odooProductsVM, null, null);


                // var ourProductAtt = await _UoW.ProductAttributeRepository.GetQuery().Where(e =>
                //     e.OdooProductAttributeOdooId != null &&
                //     existingAttrsById.Contains((int)e.OdooProductAttributeOdooId)).ToListAsync();
            }
            catch (Exception e)
            {
            }

            return false;
        }


        public async Task<(bool result, OdooCustomerResponse? data)> SendCustomerToOdoo(ApplicationUser user)
        {
            try
            {
                var token = await Login();
                if (token != null)
                {
                    var customer = new
                    {
                        token = token,
                        name = user.UserInfo?.FullName,
                        phone = user.UserInfo?.Mobile,
                        email = user.Email,
                        customer_id = user.OdooCustomerId ?? 0
                    };
                    var result = await OdooHttpClient("/create/customer", HttpMethod.Post, "application/json",
                        JsonConvert.SerializeObject(customer));
                    if (result != null)
                    {
                        var attributes = JsonSerializer.Deserialize<OdooCustomerResponse>(result);
                        return (true, attributes);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return (false, null);
        }

        public async Task<(bool result, OdooCustomerResponse? data)> SendCustomerOrEditToOdoo(string userId, int sateId)
        {
            try
            {
                var token = await Login();
                if (token == null) return (false, null);
                var user = await _userManager.FindByIdAsync(userId);

                if (user != null)
                {
                    var customerData = new
                    {
                        token,
                        name = user.UserInfo?.FullName ?? user.UserName,
                        phone = user.UserInfo?.Mobile ?? user.PhoneNumber,
                        email = user.Email,
                        customer_id = user.OdooCustomerId ?? 0,
                        state_id = sateId,
                    };


                    string endpoint;
                    if (user.OdooCustomerId.HasValue && user.OdooCustomerId > 0)
                        endpoint = "/edit/customer";
                    else
                        endpoint = "/create/customer";


                    var jsonPayload = JsonConvert.SerializeObject(customerData);
                    var result = await OdooHttpClient(endpoint, HttpMethod.Post, "application/json", jsonPayload);

                    if (result != null)
                    {
                        var response = JsonSerializer.Deserialize<OdooCustomerResponse>(result);

                        if (response?.Data is not null && response.Data.OdooCustomerId is not null)
                        {
                            user.OdooCustomerId = response.Data.OdooCustomerId ?? 0;
                            await _userManager.UpdateAsync(user);
                        }

                        return (true, response);
                    }
                }


            }
            catch (Exception e)
            {
                await _logService.AddLogAsync(new LogAddViewModel()
                {
                    ApplicationUserId = Config.GetUserId(_httpContext, _userManager),
                    IpAddress = Config.GetIpAddress(_httpContext),
                    Table = "sending customer to Odoo",
                    Action = "sending customer to Odoo",
                    Details = $"Error sending customer to Odoo: {e}",
                });
               // Console.WriteLine($"Error sending customer to Odoo: {e}");
            }

            return (false, null);
        }
        public async Task<(bool result, OdooOrderResponse? data)> SendOrderToOdoo(int orderId)
        {
            try
            {
                var token = await Login();
                if (token != null)
                {
                    var orderInfo = await _UoW.OrderRepository.GetQuery().Where(e => e.Id == orderId)
                        .Include(e => e.OrderItems)
                        .ThenInclude(e => e.ProductAttributeCombination)
                        .Include(e => e.CreatedBy)
                        .Include(e => e.UserAddress)
                        .Include(e => e.UserAddress.City)
                        .Include(e => e.UserAddress.State)
                        .FirstOrDefaultAsync();
                    if (orderInfo == null)
                    {
                        return (false, null);
                    }

                    var order_lines = new List<object>();
                    foreach (var item in orderInfo.OrderItems)
                    {
                        order_lines.Add(
                            new
                            {
                                product_id = item.ProductAttributeCombination?.VariantId,
                                product_uom_qty = item.Quantity,
                                price_unit = item.Price,
                                discount = 0
                            }
                        );
                    }

                    var order = new
                    {
                        token,
                        partner_id = orderInfo.CreatedBy?.OdooCustomerId,
                        order_full_name = orderInfo.UserAddress?.Name ?? orderInfo.CreatedBy?.UserInfo?.FullName,
                        order_mobile = orderInfo.UserAddress?.MobileNumber ?? orderInfo.CreatedBy?.UserInfo?.Mobile,
                        order_address = orderInfo.UserAddress?.GetAddressDetails(),
                        order_state = orderInfo.UserAddress?.State.EnName,
                        order_city = orderInfo.UserAddress?.City.EnName,
                        order_lines,
                        total_discount =
                            orderInfo
                                .DiscountAmount, // Optional total discount applied by adding a discount product as a line
                        shipping_method_id = orderInfo.UserAddress.City.OdooShippingId
                    };
                    var result = await OdooHttpClient("/api/sale_order/create", HttpMethod.Post, "application/json",
                        JsonConvert.SerializeObject(order), token);
                    if (result != null)
                    {
                        var orderResp = JsonSerializer.Deserialize<OdooOrderResponse>(result);
                        orderInfo.OdooOrderId = orderResp?.Data?.OdooOrderId;
                        orderInfo.OrderStatus = OrderStatus.Confirmed;
                        if (orderInfo.OdooOrderId == null) return (true, orderResp);

                        _UoW.OrderRepository.Update(orderInfo);
                        await _UoW.SaveChangesAsync(false);

                        return (true, orderResp);
                    }
                }
            }
            catch (Exception e)
            {
                await _logService.AddLogAsync(new LogAddViewModel()
                {
                    ApplicationUserId = Config.GetUserId(_httpContext, _userManager),
                    IpAddress = Config.GetIpAddress(_httpContext),
                    Table = "sending Order to Odoo",
                    Action = "sending Order to Odoo",
                    Details = $"Error sending Order to Odoo: {e}",
                });
               // Console.WriteLine(e);
            }

            return (false, null);
        }

        public async Task<bool> UpdateCategoriesFromOdooInDB_API(List<OdooCategoryVM>? model, string? userId,
            string? ipAddress)
        {
            try
            {
                if (model == null || !model.Any())
                    return false;

                return await PrepareCategoryFromOdooInDb(model, userId, ipAddress);
            }
            catch (Exception e)
            {
            }

            return false;
        }


        public async Task<bool> UpdateProductsFromOdooInDB_API(List<OdooProductVM>? model, string? userId,
            string? ipAddress)
        {
            try
            {
                if (model == null || !model.Any())
                    return false;

                return await PrepareProductsFromOdooInDb(model, userId, ipAddress);
            }
            catch (Exception e)
            {
            }

            return false;
        }

        public async Task<bool> UpdateOrderStatus_API(OdooUpdateOrderVM model, string? userId, string? ipAddress)
        {
            try
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Message = $"Enter UpdateOrderStatus_API:\n  {JsonConvert.SerializeObject(model)}",
                    Type = "Info",
                });


                var odooOrderId = model?.OdooOrderId;
                var orderByOdooOrder = await _UoW.OrderRepository.GetQuery()
                    .Where(e => odooOrderId == e.OdooOrderId).FirstOrDefaultAsync();

                if (orderByOdooOrder != null && model != null)
                {
                    orderByOdooOrder.OrderStatus = model.OrderStatus;
                    switch (orderByOdooOrder.OrderStatus)
                    {
                        case OrderStatus.Delivered:
                            orderByOdooOrder.PaymentStatus = PaymentStatus.Paid;
                            break;
                        case OrderStatus.Canceled:
                            orderByOdooOrder.CancelStatus = true;
                            break;
                        case OrderStatus.Returned:
                        case OrderStatus.Refund:
                            orderByOdooOrder.OrderReturnedInOdoo = true;
                            break;
                    }

                    orderByOdooOrder.UpdatedOnUtc = Extantion.AddUtcTime();

                    _UoW.OrderRepository.Update(orderByOdooOrder);
                    await _UoW.SaveChangesAsync(false);
                    await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                    {
                        IpAddress = ipAddress,
                        UserId = userId,
                        Message = $"Update UpdateOrderStatus_API:\n  {JsonConvert.SerializeObject(model)}",
                        Type = "Success",
                    });
                    return true;
                }
            }
            catch (Exception e)
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Message = $"Failed UpdateOrderStatus_API:\n  {e.Message}",
                    Type = "Error",
                });
            }

            return false;
        }

        public async Task<bool> UpdateWarehouseProductVariantsFromOdooInDB_API(
            List<OdooWarehouseProductVariantVM>? variantVMs, string? userId, string? ipAddress)
        {
            try
            {
                // // build lookup of incoming VMs by product ID
                // var incomingProductsById = odooProductVariantVM.Select(e => e.OdooProductId).Distinct().ToHashSet();
                //
                // var incomingVariantId = odooProductVariantVM.Select(e => e.VariantId).Distinct().ToHashSet();
                //
                //
                // var existingWarehouseProductVariants = await _UoW.WarehouseStockRepository.GetQuery()
                //     .Where(p => p.Product != null && incomingProductsById.Contains(p.Product.OdooProductId) &&
                //                 p.ProductAttributeCombination != null &&
                //                 p.ProductAttributeCombination.VariantId.HasValue &&
                //                 incomingVariantId.Contains((int)p.ProductAttributeCombination.VariantId))
                //     .Include(e => e.Product)
                //     .Include(e => e.ProductAttributeCombination)
                //     .ToListAsync();
                //
                // if (existingWarehouseProductVariants.Any())
                // {
                //     // 2) update existing products
                //     foreach (var existingWarehouseProductVariant in existingWarehouseProductVariants)
                //     {
                //         var odooProductId = existingWarehouseProductVariant.Product?.OdooProductId;
                //         var odooVariantId = existingWarehouseProductVariant.ProductAttributeCombination?.VariantId;
                //         var vm = odooProductVariantVM.FirstOrDefault(e =>
                //             e.OdooProductId == odooProductId && e.VariantId == odooVariantId);
                //
                //         if (vm != null && (vm.QTY >= existingWarehouseProductVariant.SavedQuantity))
                //         {
                //             existingWarehouseProductVariant.StockQuantity = (int)(vm.QTY ?? 0);
                //             existingWarehouseProductVariant.AvailableQuantity =
                //                 (existingWarehouseProductVariant.StockQuantity -
                //                  existingWarehouseProductVariant.SavedQuantity);
                //
                //             _UoW.WarehouseStockRepository.Update(existingWarehouseProductVariant);
                //         }
                //     }
                //
                //     // 3) save everything in one go
                //     await _UoW.SaveChangesAsync(false);
                //     return true;
                // }

                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Message = $"Enter UpdateWarehouseProductVariants:\n  {JsonConvert.SerializeObject(variantVMs)}",
                    Type = "Info",
                });


                if (variantVMs == null)
                    return false;

                // Build a lookup of incoming VMs by (ProductId, VariantId)
                var vmLookup = variantVMs
                    .Where(vm => vm is { OdooProductId: not null, VariantId: > 0 })
                    .ToDictionary(
                        vm => (ProductId: vm.OdooProductId.Value, VariantId: vm.VariantId),
                        vm => vm);

                if (!vmLookup.Any())
                    return false;

                var productIds = vmLookup.Keys.Select(k => k.ProductId).ToHashSet();
                var variantIds = vmLookup.Keys.Select(k => k.VariantId).ToHashSet();

                // Fetch only the warehouse records we may need to update
                var records = await _UoW.WarehouseStockRepository.GetQuery()
                    .Where(ws =>
                        ws.Product != null
                        && ws.Product.OdooProductId.HasValue
                        && productIds.Contains(ws.Product.OdooProductId.Value)
                        && ws.ProductAttributeCombination != null && ws.ProductAttributeCombination.VariantId != null
                        && variantIds.Contains(ws.ProductAttributeCombination.VariantId.Value))
                    .Include(ws => ws.Product)
                    .Include(ws => ws.ProductAttributeCombination)
                    .ToListAsync();

                bool anyUpdated = false;

                foreach (var record in records)
                {
                    var key = (
                        ProductId: record.Product.OdooProductId!.Value,
                        VariantId: record.ProductAttributeCombination!.VariantId!.Value
                    );

                    if (!vmLookup.TryGetValue(key, out var vm)
                        || vm.QTY < record.SavedQuantity)
                        continue;

                    int newStock = (int)(vm.QTY ?? 0);
                    record.StockQuantity = newStock;
                    record.AvailableQuantity = newStock - record.SavedQuantity;

                    _UoW.WarehouseStockRepository.Update(record);
                    anyUpdated = true;
                }

                if (anyUpdated)
                    await _UoW.SaveChangesAsync(false);


                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Success",
                    Message =
                        $"Success add UpdateWarehouseProductVariants:\n  {JsonConvert.SerializeObject(variantVMs)}",
                });
                return anyUpdated;
            }
            catch (Exception e)
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Message = $"Failed add UpdateWarehouseProductVariants:\n  {e.Message}",
                    Type = "Error",
                });
            }

            return false;
        }

        public async Task<List<OdooWarehouseProductVariantWithQuantityResponseVM>>
            CheckWarehouseProductVariantWithQuantities_API(List<OdooWarehouseProductVariantWithQuantityVM>? model,
                string? userId, string? ipAddress)
        {
            try
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Info",
                    Message =
                        $"Enter CheckWarehouseProductVariantWithQuantities:\n  {JsonConvert.SerializeObject(model)}",
                });
                // 1) Guard: nothing to do if input is null or empty
                if (model == null)
                    return new List<OdooWarehouseProductVariantWithQuantityResponseVM>();

                // 2) Build a lookup from VariantId → requested QTY
                var qtyByVariant = model
                    .Where(r => r.VariantId != 0) // skip any bad entries
                    .ToDictionary(r => r.VariantId, r => r.QTY);

                if (!qtyByVariant.Any())
                    return new List<OdooWarehouseProductVariantWithQuantityResponseVM>();

                // 3) Fetch all matching warehouse stocks in one go
                var variantIds = qtyByVariant.Keys.ToHashSet();
                var odooProductIds = model.Select(e => e.OdooProductId).Distinct().ToHashSet();
                var stocks = await _UoW.WarehouseStockRepository.GetQuery()
                    .Where(ws =>
                        ws.Product != null && odooProductIds.Contains((int)ws.Product.OdooProductId) &&
                        ws.ProductAttributeCombination != null &&
                        ws.ProductAttributeCombination.VariantId.HasValue &&
                        variantIds.Contains(ws.ProductAttributeCombination.VariantId.Value))
                    .Include(e => e.ProductAttributeCombination)
                    .ToListAsync();

                // 4) Project into response VMs
                var response = stocks
                    .Select(ws =>
                    {
                        int vid = ws.ProductAttributeCombination!.VariantId!.Value;
                        int requestedQty = qtyByVariant.TryGetValue(vid, out var q) ? (int)q : 0;
                        return new OdooWarehouseProductVariantWithQuantityResponseVM
                        {
                            VariantId = vid,
                            QTY = requestedQty,
                            Allow = requestedQty >= ws.SavedQuantity,
                            SavedQuantity = ws.SavedQuantity,
                            StockQuantity = ws.StockQuantity,
                            AvailableQuantity = ws.AvailableQuantity
                        };
                    })
                    .ToList();


                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Success",
                    Message =
                        $"Success Checked CheckWarehouseProductVariantWithQuantities:\n  {JsonConvert.SerializeObject(model)} \n\n Response: \n  {JsonConvert.SerializeObject(response)}",
                });
                return response;
            }
            catch (Exception e)
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Error",
                    Message = $"Failed Checked CheckWarehouseProductVariantWithQuantities:\n  {e.Message}",
                });
            }

            return new List<OdooWarehouseProductVariantWithQuantityResponseVM>();
        }

        public async Task<bool> UpdateProductVariantsFromOdooInDB_API(List<OdooProductVariantVM>? model, string? userId,
            string? ipAddress)
        {
            try
            {
                if (model == null || !model.Any())
                    return false;

                return await PrepareProductVariantsFromOdooInDB_API(model, userId, ipAddress);
            }
            catch (Exception e)
            {
            }

            return false;
        }

        public async Task<bool> UpdateAttributesFromOdooInDB_API(List<OdooProductAttributeVM>? model, string? userId,
            string? ipAddress)
        {
            try
            {
                if (model == null || !model.Any())
                    return false;

                return await PrepareAttributesFromOdooInDb(model, userId, ipAddress);
            }
            catch (Exception e)
            {
            }

            return false;
        }

        public async Task<bool> UpdateCategoryFromOdooInDB()
        {
            try
            {
                // 1) fetch DTOs
                var list = await GetCategoriesFromOdoo();
                if (list == null || !list.Any())
                    return false;

                return await PrepareCategoryFromOdooInDb(list, null, null);
            }
            catch (Exception e)
            {
            }

            return false;
        }

        public async Task<bool> UpdateAttributesFromOdooInDB()
        {
            try
            {
                // 1) fetch DTOs
                var odooAttrs = await GetAttributesFromOdoo();
                if (odooAttrs == null || !odooAttrs.Any())
                    return false;

                return await PrepareAttributesFromOdooInDb(odooAttrs, null, null);
                ;
            }
            catch (Exception e)
            {
            }

            return false;
        }

        public async Task<bool> GetShippingMethods_API(string? userId,
            string? ipAddress)
        {
            try
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Message = "Enter GetShippingMethods_API",
                    Type = "Info",
                });


                var token = await Login();
                if (token != null)
                {
                    var shippingMethodsVm = await GetShippingMethodsFromOdoo();
                    if (shippingMethodsVm != null && shippingMethodsVm.Any())
                    {
                        var shippingMethods = _mapper.Map<List<OdooShippingMethod>>(shippingMethodsVm);

                        var shippingMethodIds = shippingMethods.Select(e => e.OdooShippingId).ToHashSet();

                        var existMethods = await _UoW.OdooShippingMethodRepository.GetQuery()
                            .Where(e => shippingMethodIds.Contains(e.OdooShippingId)).ToListAsync();

                        var existCities = await _UoW.CityRepository.GetQuery()
                            .Where(e => e.OdooShippingId != null && shippingMethodIds.Contains(e.OdooShippingId.Value))
                            .ToListAsync();

                        var existIds = existMethods.Select(e => e.OdooShippingId).ToHashSet();

                        var dbChanges = false;
                        //update if exist and add if not 
                        foreach (var shippingMethod in shippingMethods.Where(d => existIds.Contains(d.OdooShippingId)))
                        {
                            var existMethod =
                                existMethods.FirstOrDefault(e => e.OdooShippingId == shippingMethod.OdooShippingId);

                            var existCity =
                                existCities.FirstOrDefault(e => e.OdooShippingId == shippingMethod.OdooShippingId);
                            if (existMethod != null)
                            {
                                existMethod.Name = shippingMethod.Name;
                                existMethod.ArName = shippingMethod.ArName ?? shippingMethod.Name;
                                existMethod.FixedPrice = shippingMethod.FixedPrice;
                                existMethod.UpdatedOnUtc = Extantion.AddUtcTime();
                                _UoW.OdooShippingMethodRepository.Update(existMethod);
                                if (!dbChanges)
                                {
                                    dbChanges = true;
                                }
                            }

                            if (existCity != null)
                            {
                                existCity.EnName = shippingMethod.Name;
                                existCity.ArName = shippingMethod.ArName ?? shippingMethod.Name;
                                existCity.DeliveryCharge = shippingMethod.FixedPrice;
                                existCity.UpdatedOnUtc = Extantion.AddUtcTime();
                                _UoW.CityRepository.Update(existCity);
                            }
                        }

                        var newMethods = shippingMethods.Where(d => !existIds.Contains(d.OdooShippingId)).ToList();
                        if (newMethods.Any())
                        {
                            if (!dbChanges)
                            {
                                dbChanges = true;
                            }

                            var newCities = _mapper.Map<List<City>>(shippingMethodsVm);

                            await _UoW.CityRepository.AddRangeAsync(newCities);
                            await _UoW.OdooShippingMethodRepository.AddRangeAsync(newMethods);
                        }

                        if (dbChanges)
                        {
                            await _UoW.SaveChangesAsync(false);
                        }

                        // await _UoW.OdooShippingMethodRepository.AddRangeAsync(shippingMethods);
                        await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                        {
                            IpAddress = ipAddress,
                            UserId = userId,
                            Message = "Success GetShippingMethods_API",
                            Type = "Info",
                        });
                        await UpdateShippingMethodsFromOdooInDB_API(shippingMethodsVm, userId, ipAddress);
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Message = $"Failed GetShippingMethods_API:\n  {e.Message}",
                    Type = "Error",
                });
            }

            return false;
        }


        public async Task<bool> UpdateShippingMethods_API(OdooUpdateOrderVM model, string? userId, string? ipAddress)
        {
            try
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Message = $"Enter UpdateOrderStatus_API:\n  {JsonConvert.SerializeObject(model)}",
                    Type = "Info",
                });


                var odooOrderId = model?.OdooOrderId;
                var orderByOdooOrder = await _UoW.OrderRepository.GetQuery()
                    .Where(e => odooOrderId == e.OdooOrderId).FirstOrDefaultAsync();

                if (orderByOdooOrder != null && model != null)
                {
                    orderByOdooOrder.OrderStatus = model.OrderStatus;
                    switch (orderByOdooOrder.OrderStatus)
                    {
                        case OrderStatus.Delivered:
                            orderByOdooOrder.PaymentStatus = PaymentStatus.Paid;
                            break;
                        case OrderStatus.Canceled:
                            orderByOdooOrder.CancelStatus = true;
                            break;
                        case OrderStatus.Returned:
                        case OrderStatus.Refund:
                            orderByOdooOrder.OrderReturnedInOdoo = true;
                            break;
                    }

                    orderByOdooOrder.UpdatedOnUtc = Extantion.AddUtcTime();

                    _UoW.OrderRepository.Update(orderByOdooOrder);
                    await _UoW.SaveChangesAsync(false);
                    await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                    {
                        IpAddress = ipAddress,
                        UserId = userId,
                        Message = $"Update UpdateOrderStatus_API:\n  {JsonConvert.SerializeObject(model)}",
                        Type = "Success",
                    });
                    return true;
                }
            }
            catch (Exception e)
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Message = $"Failed UpdateOrderStatus_API:\n  {e.Message}",
                    Type = "Error",
                });
            }

            return false;
        }

        #endregion


        #region Prepare

        private async Task<bool> LoadExistLocalProductAndAttributeMapping(List<OdooProductVM> odooProductsVM,
            string? userId,
            string? ipAddress)
        {
            try
            {
                var catVmIds = odooProductsVM.Select(e => e.CategoryId).ToHashSet();
                var categories = await _UoW.CategoryRepository.GetQuery()
                    .Where(e => catVmIds.Contains(e.OdooCategoryId)).ToListAsync();

                var existingAttrsById = odooProductsVM.Select(d => d.OdooProductId).ToHashSet();
                var existProduct = await _UoW.ProductRepository.GetQuery().Where(e =>
                        e.OdooProductId.HasValue && existingAttrsById.Contains((int)e.OdooProductId))
                    .Include(e => e.ProductCategories)
                    .Include(e => e.ProductAttributeCombinations)
                    .Include(e => e.ProductAttributeMappings)
                    .ToListAsync();

                var warehouseId = await _UoW.WarehouseyRepository.GetQuery().Select(e => e.Id).FirstOrDefaultAsync();
                foreach (var product in existProduct)
                {
                    var productVm = odooProductsVM.FirstOrDefault(d => d.OdooProductId == product.OdooProductId);
                    if (productVm != null)
                    {
                        var selectedCategory =
                            categories.Where(e => e.OdooCategoryId == productVm.CategoryId).FirstOrDefault();


                        product.EnName = productVm.Name;
                        product.ArName = productVm?.ArName ?? productVm.Name;
                        ;
                        product.EnShortDescription = productVm.Description;
                        product.EnFullDescription = productVm.Description;
                        product.SKU = productVm.Variants?.FirstOrDefault()?.SKU;
                        product.OdooProductId = productVm.OdooProductId;
                        product.NoOdooPicture = false;
                        var minPrice = productVm.Variants?.Where(d => d.Price != null).Select(e => e.Price).Min() ?? 0;
                        product.Price ??= new Price();
                        product.Price.ProductPrice = minPrice;
                        product.Price.LowestProductAttributesCombinePrice = minPrice;


                        if (selectedCategory != null)
                        {
                            _UoW.ProductCategoryRepository.DeleteRange(product.ProductCategories);
                            product.ProductCategories = new List<ProductCategory>()
                                { new() { CategoryId = selectedCategory.Id } };
                        }


                        var productAttributeCombination = new List<ProductAttributeCombination>();

                        if (productVm.Variants != null && productVm.Variants.Any())
                        {
                            var attribute_lines =
                                productVm.Variants.SelectMany(d => d.Lines).Distinct().ToList();

                            var existLineIds = new List<int>();
                            var existValueIds = new List<int>();
                            if (product.ProductAttributeMappings != null && product.ProductAttributeMappings.Any())
                            {
                                var mapping_ids = product.ProductAttributeMappings.Select(e => e.Id).ToHashSet();

                                var getExistAttrValues = await _UoW.ProductAttributeValueRepository.GetQuery()
                                    .Where(e => e.ProductAttributeMappingId.HasValue &&
                                                mapping_ids.Contains((int)e.ProductAttributeMappingId))
                                    .ToListAsync();


                                foreach (var getExistAttrValue in getExistAttrValues)
                                {
                                    var valueVm = attribute_lines.FirstOrDefault(e =>
                                        e.LineId == getExistAttrValue.OdooProductAttributeValueId &&
                                        e.ValueIds == getExistAttrValue.OdooProductAttributeOdooValueId);
                                    if (valueVm != null && !string.Equals(getExistAttrValue.EnName, valueVm?.ValueName,
                                            StringComparison.Ordinal))
                                    {
                                        getExistAttrValue.EnName = valueVm?.ValueName ?? String.Empty;
                                        getExistAttrValue.ArName = valueVm?.ValueName ?? String.Empty;

                                        _UoW.ProductAttributeValueRepository.Update(getExistAttrValue);
                                    }

                                    existLineIds.Add(valueVm.LineId);
                                    existValueIds.Add((int)valueVm.ValueIds);
                                }
                            }

                            var variantsAttributesIds =
                                productVm.Variants.SelectMany(d => d.Lines).Select(d => d.LineId).Distinct().ToList()
                                    .Except(existLineIds).ToList();

                            var variantsAttributesValueIds =
                                productVm.Variants.SelectMany(d => d.Lines).Select(d => (int)d.ValueIds)
                                    .Distinct().ToList().Except(existValueIds).ToList();

                            var getAttributes = await _UoW.ProductAttributeRepository.GetQuery()
                                .Where(e => e.OdooProductAttributeOdooId.HasValue &&
                                            variantsAttributesIds.Contains((int)e.OdooProductAttributeOdooId))
                                .Include(e => e.PredefinedValues)
                                .ToListAsync();
                            if (getAttributes.Any())
                            {
                                var productAttributeMappings = new List<ProductAttributeMapping>();

                                foreach (var attribute in getAttributes)
                                {
                                    var attributeValues = new List<ProductAttributeValue>();

                                    if (attribute.PredefinedValues != null && attribute.PredefinedValues.Any())
                                    {
                                        var productAttributeValues = attribute.PredefinedValues
                                            .Where(d => d.OdooProductAttributeOdooValueId.HasValue &&
                                                        variantsAttributesValueIds.Contains(
                                                            (int)d.OdooProductAttributeOdooValueId))
                                            .Select(e => new ProductAttributeValue
                                            {
                                                OdooProductAttributeOdooValueId = e.OdooProductAttributeOdooValueId,
                                                OdooProductAttributeValueId = attribute.OdooProductAttributeOdooId,
                                                EnName = e.EnName,
                                                ArName = e.ArName,

                                                Id = 0,
                                            })
                                            .ToList();
                                        attributeValues.AddRange(productAttributeValues);
                                    }

                                    productAttributeMappings.Add(new ProductAttributeMapping()
                                    {
                                        Id = 0,
                                        ProductAttributeId = attribute.Id,
                                        ProductId = product.Id,
                                        AttributeValues = attributeValues,
                                        IncludeInFilter = true,
                                    });
                                }

                                if (productAttributeMappings.Any())
                                {
                                    await _UoW.ProductAttributeMappingRepository
                                        .AddRangeAsync(productAttributeMappings);
                                    await _UoW.SaveChangesAsync(false);
                                }
                            }

                            var lines = new List<ProductAttributeCombinationValue>();
                            var productAttributeValue = new List<ProductAttributeValue>();

                            var existVariantIds = product.ProductAttributeCombinations?.Select(e => e.VariantId)
                                .ToHashSet();
                            foreach (var variant in productVm.Variants.Where(e =>
                                         existVariantIds == null || !existVariantIds.Contains(e.VariantId)))
                            {
                                if (variant.Lines != null && variant.Lines.Any())
                                {
                                    var odooValueIds = variant.Lines.Select(d => d.ValueIds).ToHashSet();
                                    productAttributeValue = await _UoW.ProductAttributeValueRepository
                                        .GetQuery()
                                        .Where(e => odooValueIds.Contains(e.OdooProductAttributeOdooValueId))
                                        .ToListAsync();

                                    if (productAttributeValue.Any())
                                    {
                                        foreach (var lineVm in variant.Lines)
                                        {
                                            if (lineVm.ValueIds != null && lineVm.ValueIds > 0)
                                            {
                                                var value = productAttributeValue.FirstOrDefault(e =>
                                                    e.OdooProductAttributeOdooValueId == lineVm.ValueIds);
                                                if (value != null)
                                                {
                                                    lines.Add(new ProductAttributeCombinationValue()
                                                    {
                                                        ProductAttributeValueId = value.Id,
                                                    });
                                                }
                                            }
                                        }
                                    }
                                }

                                if (lines.Any())
                                {
                                    var selectedLineIds =
                                        lines.Select(e => e.ProductAttributeValueId).Distinct().ToList();
                                    var variantName = string.Join(',',
                                        productAttributeValue.Where(e => selectedLineIds.Contains(e.Id))
                                            .Select(e => e.EnName).ToList());
                                    productAttributeCombination.Add(new ProductAttributeCombination()
                                    {
                                        ProductId = product.Id,
                                        VariantId = variant.VariantId,
                                        Published = true,
                                        CombinationValuesNames = variantName,
                                        SKU = variant.SKU,
                                        Description = variant.Description,
                                        Price = variant.Price ?? 0,
                                        CombinationValues = lines,
                                        WarehouseStock = new List<WarehouseStock>()
                                        {
                                            new()
                                            {
                                                ProductId = product.Id,
                                                AvailableQuantity = (int?)variant.QTY ?? 0,
                                                WarehouseId = warehouseId,
                                                StockQuantity = (int?)variant.QTY ?? 0,
                                            }
                                        },
                                    });
                                }
                            }
                        }

                        if (productAttributeCombination.Any())
                        {
                            await _UoW.ProductAttributeCombinationRepository.AddRangeAsync(
                                productAttributeCombination);
                        }

                        _UoW.ProductRepository.Update(product);
                    }

                    await _UoW.SaveChangesAsync(false);
                    _backgroundJobClient.Enqueue<IOdooService>(service =>
                        service.UpdateProductsPictureFromOdooInDB_API(userId, ipAddress, null));
                }


                return true;
            }
            catch (Exception e)
            {
            }

            return false;
        }

        private async Task<bool> LoadNewLocalProductAndAttributeMapping(List<OdooProductVM> odooProductsVM,
            string? userId,
            string? ipAddress)
        {
            try
            {
                var catVmIds = odooProductsVM.Select(e => e.CategoryId).ToHashSet();
                var categories = await _UoW.CategoryRepository.GetQuery()
                    .Where(e => catVmIds.Contains(e.OdooCategoryId)).ToListAsync();

                var warehouseId = await _UoW.WarehouseyRepository.GetQuery().Select(e => e.Id).FirstOrDefaultAsync();

                foreach (var productVm in odooProductsVM)
                {
                    var selectedCategory =
                        categories.Where(e => e.OdooCategoryId == productVm.CategoryId).FirstOrDefault();
                    var texCategory = await _UoW.TaxCategoryRepository.GetQuery().Where(e => !e.Hidden)
                        .FirstOrDefaultAsync();
                    var newLocalProduct = new Product
                    {
                        TaxCategoryId = texCategory?.Id,
                        Published = false,
                        EnName = productVm.Name,
                        ArName = productVm.ArName ?? productVm.Name,
                        EnShortDescription = productVm.Description,
                        EnFullDescription = productVm.Description,
                        SKU = productVm.Variants?.FirstOrDefault()?.SKU,
                        OdooProductId = productVm.OdooProductId,
                        DisplayOrder = 10,
                    };
                    var minPrice = productVm.Variants?.Min(v => v.Price ?? 0m);
                    newLocalProduct.Price ??= new Price();
                    newLocalProduct.Price.ProductPrice = minPrice;
                    newLocalProduct.Price.LowestProductAttributesCombinePrice = minPrice;
                    if (selectedCategory != null)
                    {
                        newLocalProduct.ProductCategories = new List<ProductCategory>()
                            { new() { ProductId = newLocalProduct.Id, CategoryId = selectedCategory.Id } };
                    }

                    await _UoW.ProductRepository.AddAsync(newLocalProduct);
                    await _UoW.SaveChangesAsync(false);


                    if (productVm.Variants != null && productVm.Variants.Any())
                    {
                        var variantsAttributesIds =
                            productVm.Variants.SelectMany(d => d.Lines).Select(d => d.LineId).Distinct().ToList();

                        var variantsAttributesValueIds =
                            productVm.Variants.SelectMany(d => d.Lines).Select(d => d.ValueIds)
                                .Distinct().ToList();

                        var getAttributes = await _UoW.ProductAttributeRepository.GetQuery()
                            .Where(e => e.OdooProductAttributeOdooId.HasValue &&
                                        variantsAttributesIds.Contains((int)e.OdooProductAttributeOdooId))
                            .Include(e => e.PredefinedValues)
                            .ToListAsync();


                        if (getAttributes.Any())
                        {
                            var productAttributeMappings = new List<ProductAttributeMapping>();

                            foreach (var attribute in getAttributes)
                            {
                                var attributeValues = new List<ProductAttributeValue>();

                                if (attribute.PredefinedValues != null && attribute.PredefinedValues.Any())
                                {
                                    var productAttributeValues = attribute.PredefinedValues
                                        .Where(d => d.OdooProductAttributeOdooValueId.HasValue &&
                                                    variantsAttributesValueIds.Contains(
                                                        d.OdooProductAttributeOdooValueId))
                                        .Select(e => new ProductAttributeValue
                                        {
                                            OdooProductAttributeOdooValueId = e.OdooProductAttributeOdooValueId,
                                            OdooProductAttributeValueId = attribute.OdooProductAttributeOdooId,
                                            EnName = e.EnName,
                                            ArName = e.ArName,
                                            Id = 0,
                                        })
                                        .ToList();
                                    attributeValues.AddRange(productAttributeValues);
                                }

                                productAttributeMappings.Add(new ProductAttributeMapping()
                                {
                                    Id = 0,
                                    ProductAttributeId = attribute.Id,
                                    ProductId = newLocalProduct.Id,
                                    AttributeValues = attributeValues,
                                    IncludeInFilter = true,
                                });
                            }

                            if (productAttributeMappings.Any())
                            {
                                await _UoW.ProductAttributeMappingRepository.AddRangeAsync(productAttributeMappings);
                                await _UoW.SaveChangesAsync(false);
                            }
                        }

                        var productAttributeCombination = new List<ProductAttributeCombination>();
                        foreach (var variant in productVm.Variants)
                        {
                            var lines = new List<ProductAttributeCombinationValue>();
                            var productAttributeValue = new List<ProductAttributeValue>();

                            if (variant.Lines != null && variant.Lines.Any())
                            {
                                var odooValueIds = variant.Lines.Select(d => d.ValueIds).ToHashSet();
                                productAttributeValue = await _UoW.ProductAttributeValueRepository
                                    .GetQuery()
                                    .Where(e => odooValueIds.Contains(e.OdooProductAttributeOdooValueId))
                                    .ToListAsync();

                                if (productAttributeValue.Any())
                                {
                                    foreach (var lineVm in variant.Lines)
                                    {
                                        if (lineVm.ValueIds != null && lineVm.ValueIds > 0)
                                        {
                                            var value = productAttributeValue.FirstOrDefault(e =>
                                                e.OdooProductAttributeOdooValueId == lineVm.ValueIds);
                                            if (value != null)
                                            {
                                                lines.Add(new ProductAttributeCombinationValue()
                                                {
                                                    ProductAttributeValueId = value.Id,
                                                });
                                            }
                                        }
                                    }
                                }
                            }

                            if (lines.Any())
                            {
                                var selectedLineIds = lines.Select(e => e.ProductAttributeValueId).Distinct().ToList();
                                var variantName = string.Join(',',
                                    productAttributeValue.Where(e => selectedLineIds.Contains(e.Id))
                                        .Select(e => e.EnName).ToList());
                                productAttributeCombination.Add(new ProductAttributeCombination()
                                {
                                    ProductId = newLocalProduct.Id,
                                    VariantId = variant.VariantId,
                                    CombinationValuesNames = variantName,
                                    SKU = variant.SKU,
                                    Description = variant.Description,
                                    Price = variant.Price ?? 0,
                                    CombinationValues = lines,
                                    Published = true,
                                    WarehouseStock = new List<WarehouseStock>()
                                    {
                                        new()
                                        {
                                            ProductId = newLocalProduct.Id,
                                            AvailableQuantity = (int?)variant.QTY ?? 0,
                                            WarehouseId = warehouseId,
                                            StockQuantity = (int?)variant.QTY ?? 0,
                                        }
                                    }
                                });
                            }
                        }

                        if (productAttributeCombination.Any())
                        {
                            await _UoW.ProductAttributeCombinationRepository.AddRangeAsync(
                                productAttributeCombination);
                        }
                    }

                    await _UoW.SaveChangesAsync(false);
                    _backgroundJobClient.Enqueue<IOdooService>(service =>
                        service.UpdateProductsPictureFromOdooInDB_API(userId, ipAddress, null));
                }


                return true;
            }
            catch (Exception e)
            {
            }

            return false;
        }

        private async Task<bool> PrepareProductsFromOdooInDb(List<OdooProductVM> odooProductsVM, string? userId,
            string? ipAddress)
        {
            try
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Info",
                    Message = $"Enter PrepareProducts:\n  {JsonConvert.SerializeObject(odooProductsVM)}",
                });
                // build lookup of incoming VMs by product ID
                var incomingById = odooProductsVM.ToDictionary(vm => vm.OdooProductId);
                var incomingIds = incomingById.Keys.ToList();

                // load all existing products + variants + lines
                var existingProducts = await _UoW.OdooProductRepository.GetQuery()
                    .Where(p => incomingById.Keys.Contains(p.OdooProductId))
                    .Include(p => p.Variants)!
                    .ThenInclude(v => v.Lines)
                    .ToListAsync();

                // 3) Load local Products with nav props
                var existingLocalProducts = _UoW.ProductRepository.GetQuery()
                    .Where(p => p.OdooProductId.HasValue && incomingIds.Contains(p.OdooProductId.Value))
                    .Select(e => e.OdooProductId)
                    .ToHashSet();


                if (existingLocalProducts != null && existingLocalProducts.Any())
                {
                    var existLocalProductsVM =
                        odooProductsVM.Where(vm => existingLocalProducts.Contains(vm.OdooProductId)).ToList();
                    if (existLocalProductsVM.Any())
                    {
                        await LoadExistLocalProductAndAttributeMapping(existLocalProductsVM, userId, ipAddress);
                    }
                }
                else
                {
                    var newLocalProductsVM =
                        odooProductsVM.Where(vm => !existingLocalProducts.Contains(vm.OdooProductId)).ToList();
                    if (newLocalProductsVM.Any())
                    {
                        await LoadNewLocalProductAndAttributeMapping(newLocalProductsVM, userId, ipAddress);
                    }
                }

                // split into new vs existing
                var existingIds = existingProducts.Select(p => p.OdooProductId).ToHashSet();
                var newProductsVM = odooProductsVM.Where(vm => !existingIds.Contains(vm.OdooProductId)).ToList();

                // 1) add entirely new products (AutoMapper will handle nested variants/lines)
                if (newProductsVM.Any())
                {
                    var newProducts = _mapper.Map<List<OdooProduct>>(newProductsVM);
                    await _UoW.OdooProductRepository.AddRangeAsync(newProducts);
                }

                // 2) update existing products
                foreach (var product in existingProducts)
                {
                    var vm = incomingById[product.OdooProductId];

                    // — update product info
                    if (product.Name != vm.Name)
                        product.Name = vm.Name;

                    if (product.ArName != vm.ArName)
                        product.ArName = vm.ArName ?? vm.Name;

                    if (product.Description != vm.Description)
                        product.Description = vm.Description;
                    if (product.CategoryId != vm.CategoryId)
                        product.CategoryId = vm.CategoryId;


                    // prepare lookups for variants
                    var incomingVariants = vm.Variants ?? new List<OdooProductVariantVM>();
                    var incomingVarById = incomingVariants.ToDictionary(v => v.VariantId);

                    // — update or add variants
                    // a) update existing
                    foreach (var existingVar in product.Variants)
                    {
                        if (incomingVarById.TryGetValue(existingVar.VariantId, out var vmVar))
                        {
                            if (existingVar.SKU != vmVar.SKU) existingVar.SKU = vmVar.SKU;
                            if (existingVar.Price != vmVar.Price) existingVar.Price = vmVar.Price;
                            if (existingVar.QTY != vmVar.QTY) existingVar.QTY = vmVar.QTY;
                            if (existingVar.Description != vmVar.Description)
                                existingVar.Description = vmVar.Description;

                            // prepare lookups for lines
                            var incomingLines = vmVar.Lines ?? new List<OdooProductVariantLineVM>();
                            var existingLineById = existingVar.Lines.ToDictionary(l => l.LineId);

                            // i) update existing lines
                            foreach (var existingLine in existingVar.Lines)
                            {
                                if (existingLineById.TryGetValue(existingLine.LineId, out var _)) // always true
                                {
                                    var vmLine = incomingLines.FirstOrDefault(l => l.LineId == existingLine.LineId);
                                    if (vmLine != null)
                                    {
                                        if (existingLine.AttributeName != vmLine.AttributeName)
                                            existingLine.AttributeName = vmLine.AttributeName;
                                        if (existingLine.ValueName != vmLine.ValueName)
                                            existingLine.ValueName = vmLine.ValueName;
                                        if (existingLine.ValueIds != vmLine.ValueIds)
                                            existingLine.ValueIds = vmLine.ValueIds;

                                        _UoW.OdooProductVariantLineRepository.Update(existingLine);
                                    }
                                }
                            }

                            // ii) add new lines
                            var existingLineIds = existingVar.Lines.Select(l => l.LineId).ToHashSet();
                            foreach (var vmLine in incomingLines.Where(l => !existingLineIds.Contains(l.LineId)))
                            {
                                existingVar.Lines.Add(new OdooProductVariantLine
                                {
                                    LineId = vmLine.LineId,
                                    AttributeName = vmLine.AttributeName,
                                    ValueName = vmLine.ValueName,
                                    ValueIds = vmLine.ValueIds
                                });
                            }

                            _UoW.OdooProductVariantRepository.Update(existingVar);
                        }
                    }

                    // b) add brand-new variants
                    var existingVarIds = product.Variants.Select(v => v.VariantId).ToHashSet();
                    foreach (var vmVar in incomingVariants.Where(v => !existingVarIds.Contains(v.VariantId)))
                    {
                        var newVar = new OdooProductVariant
                        {
                            OdooProductId = product.OdooProductId,
                            VariantId = vmVar.VariantId,
                            SKU = vmVar.SKU,
                            Price = vmVar.Price,
                            QTY = vmVar.QTY,
                            Description = vmVar.Description,

                            Lines = (vmVar.Lines ?? new List<OdooProductVariantLineVM>())
                                .Select(l => new OdooProductVariantLine
                                {
                                    LineId = l.LineId,
                                    AttributeName = l.AttributeName,
                                    ValueName = l.ValueName,
                                    ValueIds = l.ValueIds
                                }).ToList()
                        };
                        product.Variants.Add(newVar);
                    }

                    _UoW.OdooProductRepository.Update(product);
                }

                // 3) save everything in one go
                await _UoW.SaveChangesAsync(false);

                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Success",
                    Message = $"Success Add PrepareProducts:\n  {JsonConvert.SerializeObject(odooProductsVM)}",
                });
                return true;
            }
            catch (Exception e)
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Error",
                    Message = $"Failed Add PrepareProducts:\n  {e.Message}",
                });
                return false;
            }
        }


        private async Task<bool> PrepareProductVariantsFromOdooInDB_API(List<OdooProductVariantVM> odooProductVariantVM,
            string? userId, string? ipAddress)
        {
            try
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Info",
                    Message = $"Enter PrepareProductVariants:\n  {JsonConvert.SerializeObject(odooProductVariantVM)}",
                });
                // build lookup of incoming VMs by product ID
                var incomingProductsById = odooProductVariantVM.Select(e => e.OdooProductId).Distinct().ToHashSet();

                // load all existing products + variants + lines
                var existingOdooProducts = await _UoW.OdooProductRepository.GetQuery()
                    .Where(p => incomingProductsById.Contains(p.OdooProductId))
                    .Include(p => p.Variants.Where(d => !d.Deleted))!
                    .ThenInclude(v => v.Lines)
                    .AsNoTrackingWithIdentityResolution()
                    .ToListAsync();

                var existingProducts = await _UoW.ProductRepository.GetQuery()
                    .Where(p => incomingProductsById.Contains(p.OdooProductId))
                    .AsNoTracking()
                    .ToListAsync();

                var warehouseId = await _UoW.WarehouseyRepository.GetQuery().Select(e => e.Id).FirstOrDefaultAsync();

                // 2) update existing products
                foreach (var productOdoo in existingOdooProducts)
                {
                    var newProductVariants = odooProductVariantVM
                        .Where(e => e.OdooProductId == productOdoo.OdooProductId).ToList();


                    // prepare lookups for variants

                    var newVariantlineIds = newProductVariants.SelectMany(e => e.Lines).Select(e => e.ValueIds)
                        .Distinct().ToList();
                    var productAttributeValue = await _UoW.ProductAttributeValueRepository
                        .GetQuery()
                        .Where(e => newVariantlineIds.Contains((int)e.OdooProductAttributeOdooValueId))
                        .ToListAsync();
                    // b) add brand-new variants
                    var existingVarIds = productOdoo.Variants?.Select(v => v.VariantId).ToHashSet();
                    var odooProductVariant = new List<OdooProductVariant>();
                    foreach (var vmVar in newProductVariants.Where(v =>
                                 existingVarIds == null || !existingVarIds.Contains(v.VariantId)))
                    {
                        odooProductVariant.Add(new OdooProductVariant
                        {
                            OdooProductId = (int)productOdoo.Id,
                            VariantId = vmVar.VariantId,
                            SKU = vmVar.SKU,
                            Price = vmVar.Price,
                            QTY = vmVar.QTY,
                            Description = vmVar.Description,
                            Lines = (vmVar.Lines ?? new List<OdooProductVariantLineVM>())
                                .Select(l => new OdooProductVariantLine
                                {
                                    LineId = l.LineId,
                                    AttributeName = l.AttributeName,
                                    ValueName = l.ValueName,
                                    ValueIds = l.ValueIds
                                }).ToList()
                        });

                        var variantsAttributesIds =
                            odooProductVariantVM.SelectMany(d => d.Lines).Select(d => d.LineId).Distinct().ToList();

                        var variantsAttributesValueIds =
                            odooProductVariantVM.SelectMany(d => d.Lines).Select(d => d.ValueIds)
                                .Distinct().ToList();

                        var getAttributes = await _UoW.ProductAttributeRepository.GetQuery()
                            .Where(e => e.OdooProductAttributeOdooId.HasValue &&
                                        variantsAttributesIds.Contains((int)e.OdooProductAttributeOdooId))
                            .Include(e => e.PredefinedValues)
                            .ToListAsync();

                        var productId = existingProducts.Where(e => e.OdooProductId == productOdoo.OdooProductId)
                            .Select(e => e.Id)
                            .FirstOrDefault();
                        if (getAttributes.Any())
                        {
                            var productAttributeMappings = new List<ProductAttributeMapping>();

                            foreach (var attribute in getAttributes)
                            {
                                var attributeValues = new List<ProductAttributeValue>();

                                if (attribute.PredefinedValues != null && attribute.PredefinedValues.Any())
                                {
                                    var productAttributeValues = attribute.PredefinedValues
                                        .Where(d => d.OdooProductAttributeOdooValueId.HasValue &&
                                                    variantsAttributesValueIds.Contains(
                                                        d.OdooProductAttributeOdooValueId))
                                        .Select(e => new ProductAttributeValue
                                        {
                                            OdooProductAttributeOdooValueId = e.OdooProductAttributeOdooValueId,
                                            OdooProductAttributeValueId = attribute.OdooProductAttributeOdooId,
                                            EnName = e.EnName,
                                            ArName = e.ArName,
                                            Id = 0,
                                        })
                                        .ToList();
                                    attributeValues.AddRange(productAttributeValues);
                                }

                                productAttributeMappings.Add(new ProductAttributeMapping()
                                {
                                    Id = 0,
                                    ProductAttributeId = attribute.Id,
                                    ProductId = productId,
                                    AttributeValues = attributeValues,
                                });
                            }

                            if (productAttributeMappings.Any())
                            {
                                await _UoW.ProductAttributeMappingRepository.AddRangeAsync(productAttributeMappings);
                            }
                        }


                        var lines = new List<ProductAttributeCombinationValue>();
                        if (vmVar.Lines != null && vmVar.Lines.Any())
                        {
                            if (productAttributeValue.Any())
                            {
                                foreach (var lineVm in vmVar.Lines)
                                {
                                    if (lineVm.ValueIds is > 0)
                                    {
                                        var value = productAttributeValue.FirstOrDefault(e =>
                                            e.OdooProductAttributeOdooValueId == lineVm.ValueIds);
                                        if (value != null)
                                        {
                                            lines.Add(new ProductAttributeCombinationValue()
                                            {
                                                ProductAttributeValueId = value.Id,
                                            });
                                        }
                                    }
                                }
                            }
                        }

                        var productAttributeCombination = new List<ProductAttributeCombination>();

                        if (lines.Any())
                        {
                            var selectedLineIds = lines.Select(e => e.ProductAttributeValueId).Distinct().ToList();
                            var variantName = string.Join(',',
                                productAttributeValue.Where(e => selectedLineIds.Contains(e.Id))
                                    .Select(e => e.EnName).ToList());

                            productAttributeCombination.Add(new ProductAttributeCombination()
                            {
                                ProductId = productId,
                                VariantId = vmVar.VariantId,
                                CombinationValuesNames = variantName,
                                SKU = vmVar.SKU,
                                Description = vmVar.Description,
                                Price = vmVar.Price ?? 0,
                                CombinationValues = lines,
                                Published = true,
                                WarehouseStock = new List<WarehouseStock>()
                                {
                                    new()
                                    {
                                        ProductId = productId,
                                        AvailableQuantity = (int?)vmVar.QTY ?? 0,
                                        WarehouseId = warehouseId,
                                        StockQuantity = (int?)vmVar.QTY ?? 0,
                                    }
                                }
                            });
                        }

                        if (productAttributeCombination.Any())
                        {
                            await _UoW.ProductAttributeCombinationRepository.AddRangeAsync(
                                productAttributeCombination);
                        }
                    }

                    if (odooProductVariant.Any())
                    {
                        await _UoW.OdooProductVariantRepository.AddRangeAsync(odooProductVariant);
                    }
                }

                // 3) save everything in one go
                await _UoW.SaveChangesAsync(false);

                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Success",
                    Message =
                        $"Success add PrepareProductVariants:\n  {JsonConvert.SerializeObject(odooProductVariantVM)}",
                });
                return true;
            }
            catch (Exception e)
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Error",
                    Message = $"Failed Add PrepareProductVariants:\n  {e.Message}",
                });
                return false;
            }
        }


        // private async Task<bool> PrepareProductsFromOdooInDb(List<OdooProductVM> odooProductsVM)
        // {
        //     try
        //     {
        //         // 1) Build lookups for incoming VMs
        //         var incomingById = odooProductsVM.ToDictionary(vm => vm.OdooProductId);
        //         var incomingIds = incomingById.Keys.ToList();
        //
        //         // 2) Load existing OdooProducts+Variants+Lines
        //         var existingOdooProducts = await _UoW.OdooProductRepository.GetQuery()
        //             .Where(p => incomingIds.Contains(p.OdooProductId))
        //             .Include(p => p.Variants).ThenInclude(v => v.Lines)
        //             .ToListAsync();
        //
        //         // 3) Load local Products with nav props
        //         var existingLocalProducts = await _UoW.ProductRepository.GetQuery()
        //             .Where(p => p.OdooProductId.HasValue && incomingIds.Contains(p.OdooProductId.Value))
        //             .Include(p => p.Price)
        //             .Include(p => p.Inventory)
        //             .Include(p => p.ProductAttributeMappings).ThenInclude(m => m.AttributeValues)
        //             .ToListAsync();
        //         var localByOdooId = existingLocalProducts
        //             .Where(p => p.OdooProductId.HasValue)
        //             .ToDictionary(p => p.OdooProductId!.Value);
        //
        //         // 4) Identify new vs existing Odoo
        //         var existingOdooIds = existingOdooProducts.Select(p => p.OdooProductId).ToHashSet();
        //         var newOdooVMs = odooProductsVM.Where(vm => !existingOdooIds.Contains(vm.OdooProductId)).ToList();
        //
        //         // 5) Create new Odoo + local Products
        //         if (newOdooVMs.Any())
        //         {
        //             var newOdooEntities = _mapper.Map<List<OdooProduct>>(newOdooVMs);
        //             await _UoW.OdooProductRepository.AddRangeAsync(newOdooEntities);
        //             await _UoW.SaveChangesAsync(false);
        //
        //             var variants = newOdooEntities.SelectMany(o => o.Variants);
        //             var variantList = new List<ProductAttributeMapping>();
        //             foreach (var variant in variants)
        //             {
        //                 variantList.Add(new ProductAttributeMapping()
        //                 {
        //                     SKU = variant.SKU,
        //                     VariantId = variant.VariantId,
        //                     pri
        //                 });
        //             }
        //             var newLocalProducts = newOdooEntities.Select(o => new Product
        //             {
        //                 EnName = o.Name,
        //                 ArName = o.Name,
        //                 EnShortDescription = o.Description,
        //                 EnFullDescription = o.Description,
        //                 SKU = o.Variants.FirstOrDefault()?.SKU,
        //                 OdooProductId = o.OdooProductId,
        //                 Price = new Price { ProductPrice = o.Variants.Min(v => v.Price ?? 0m) },
        //                 ProductAttributeMappings =
        //                 // Inventory = new Inventory { Stock = (int)o.Variants.Sum(v => v.QTY ?? 0) }
        //             }).ToList();
        //             await _UoW.ProductRepository.AddRangeAsync(newLocalProducts);
        //         }
        //
        //         // 6) Update existing Odoo + local Products
        //         foreach (var odoo in existingOdooProducts)
        //         {
        //             var vm = incomingById[odoo.OdooProductId];
        //
        //             // -- sync OdooProduct fields --
        //             bool odooChanged = false;
        //             if (odoo.Name != vm.Name)
        //             {
        //                 odoo.Name = vm.Name;
        //                 odooChanged = true;
        //             }
        //
        //             if (odoo.Description != vm.Description)
        //             {
        //                 odoo.Description = vm.Description;
        //                 odooChanged = true;
        //             }
        //
        //             if (odoo.CategoryId != vm.CategoryId)
        //             {
        //                 odoo.CategoryId = vm.CategoryId;
        //                 odooChanged = true;
        //             }
        //
        //             if (odooChanged) _UoW.OdooProductRepository.Update(odoo);
        //
        //             // -- sync Variants & Lines --
        //             var incomingVariants = vm.Variants ?? new List<OdooProductVariantVM>();
        //             var incomingVarById = incomingVariants.ToDictionary(v => v.VariantId);
        //
        //             // update existing variants
        //             foreach (var existingVar in odoo.Variants)
        //             {
        //                 if (!incomingVarById.TryGetValue(existingVar.VariantId, out var vmVar))
        //                     continue;
        //
        //                 bool varChanged = false;
        //                 if (existingVar.SKU != vmVar.SKU)
        //                 {
        //                     existingVar.SKU = vmVar.SKU;
        //                     varChanged = true;
        //                 }
        //
        //                 if (existingVar.Price != vmVar.Price)
        //                 {
        //                     existingVar.Price = vmVar.Price;
        //                     varChanged = true;
        //                 }
        //
        //                 if (existingVar.QTY != vmVar.QTY)
        //                 {
        //                     existingVar.QTY = vmVar.QTY;
        //                     varChanged = true;
        //                 }
        //
        //                 if (existingVar.Description != vmVar.Description)
        //                 {
        //                     existingVar.Description = vmVar.Description;
        //                     varChanged = true;
        //                 }
        //
        //                 var incomingLines = vmVar.Lines ?? new List<OdooProductVariantLineVM>();
        //                 var existingLineById = existingVar.Lines.ToDictionary(l => l.LineId);
        //
        //                 // update existing lines
        //                 foreach (var existingLine in existingVar.Lines)
        //                 {
        //                     if (!existingLineById.TryGetValue(existingLine.LineId, out _))
        //                         continue;
        //
        //                     var vmLine = incomingLines.First(l => l.LineId == existingLine.LineId);
        //                     if (existingLine.AttributeName != vmLine.AttributeName)
        //                         existingLine.AttributeName = vmLine.AttributeName;
        //                     if (existingLine.ValueName != vmLine.ValueName)
        //                         existingLine.ValueName = vmLine.ValueName;
        //                     if (existingLine.ValueIds != vmLine.ValueIds)
        //                         existingLine.ValueIds = vmLine.ValueIds;
        //
        //                     _UoW.OdooProductVariantLineRepository.Update(existingLine);
        //                 }
        //
        //                 // add new lines
        //                 var existingLineIds = existingVar.Lines.Select(l => l.LineId).ToHashSet();
        //                 foreach (var vmLine in incomingLines.Where(l => !existingLineIds.Contains(l.LineId)))
        //                 {
        //                     existingVar.Lines.Add(new OdooProductVariantLine
        //                     {
        //                         LineId = vmLine.LineId,
        //                         AttributeName = vmLine.AttributeName,
        //                         ValueName = vmLine.ValueName,
        //                         ValueIds = vmLine.ValueIds
        //                     });
        //                 }
        //
        //                 if (varChanged)
        //                     _UoW.OdooProductVariantRepository.Update(existingVar);
        //             }
        //
        //             // add brand-new variants
        //             var existingVarIds = odoo.Variants.Select(v => v.VariantId).ToHashSet();
        //             foreach (var vmVar in incomingVariants.Where(v => !existingVarIds.Contains(v.VariantId)))
        //             {
        //                 var newVar = new OdooProductVariant
        //                 {
        //                     VariantId = vmVar.VariantId,
        //                     SKU = vmVar.SKU,
        //                     Price = vmVar.Price,
        //                     QTY = vmVar.QTY,
        //                     Description = vmVar.Description,
        //                     Lines = (vmVar.Lines ?? new List<OdooProductVariantLineVM>())
        //                         .Select(l => new OdooProductVariantLine
        //                         {
        //                             LineId = l.LineId,
        //                             AttributeName = l.AttributeName,
        //                             ValueName = l.ValueName,
        //                             ValueIds = l.ValueIds
        //                         }).ToList()
        //                 };
        //                 odoo.Variants.Add(newVar);
        //             }
        //
        //             // -- sync local Product --
        //             if (localByOdooId.TryGetValue(odoo.OdooProductId, out var local))
        //             {
        //                 bool localChanged = false;
        //                 if (local.EnName != odoo.Name)
        //                 {
        //                     local.EnName = odoo.Name;
        //                     localChanged = true;
        //                 }
        //
        //                 if (local.ArName != odoo.Name)
        //                 {
        //                     local.ArName = odoo.Name;
        //                     localChanged = true;
        //                 }
        //
        //                 if (local.EnShortDescription != odoo.Description)
        //                 {
        //                     local.EnShortDescription = odoo.Description;
        //                     localChanged = true;
        //                 }
        //
        //                 if (local.EnFullDescription != odoo.Description)
        //                 {
        //                     local.EnFullDescription = odoo.Description;
        //                     localChanged = true;
        //                 }
        //
        //                 var firstSku = odoo.Variants.FirstOrDefault()?.SKU;
        //                 if (firstSku != null && local.SKU != firstSku)
        //                 {
        //                     local.SKU = firstSku;
        //                     localChanged = true;
        //                 }
        //
        //                 var minPrice = odoo.Variants.Min(v => v.Price ?? 0m);
        //                 if (local.Price == null)
        //                 {
        //                     local.Price = new Price { ProductPrice = minPrice };
        //                     localChanged = true;
        //                 }
        //                 else if (local.Price.ProductPrice != minPrice)
        //                 {
        //                     local.Price.ProductPrice = minPrice;
        //                     localChanged = true;
        //                 }
        //
        //                 // var totalQty = (int)odoo.Variants.Sum(v => v.QTY ?? 0);
        //                 // if (local.Inventory == null)
        //                 // {
        //                 //     local.Inventory = new Inventory { Stock = totalQty };
        //                 //     localChanged = true;
        //                 // }
        //                 // else if (local.Inventory.Stock != totalQty)
        //                 // {
        //                 //     local.Inventory.Stock = totalQty;
        //                 //     localChanged = true;
        //                 // }
        //
        //                 if (localChanged)
        //                     _UoW.ProductRepository.Update(local);
        //
        //                 // -- sync attribute mappings --
        //                 foreach (var variant in odoo.Variants)
        //                 {
        //                     foreach (var line in variant.Lines)
        //                     {
        //                         var prodAttr = await _UoW.ProductAttributeRepository.GetQuery()
        //                             .FirstOrDefaultAsync(pa => pa.EnName == line.AttributeName);
        //                         if (prodAttr == null) continue;
        //
        //                         var mapping = local.ProductAttributeMappings?
        //                             .FirstOrDefault(m => m.ProductAttributeId == prodAttr.Id);
        //                         if (mapping == null)
        //                         {
        //                             mapping = new ProductAttributeMapping
        //                             {
        //                                 ProductId = local.Id,
        //                                 ProductAttributeId = prodAttr.Id,
        //                                 AttributeType = AttributeType.Size,
        //                                 IncludeInFilter = false,
        //                                 AttributeValues = new List<ProductAttributeValue>()
        //                             };
        //                             local.ProductAttributeMappings ??= new List<ProductAttributeMapping>();
        //                             local.ProductAttributeMappings.Add(mapping);
        //                         }
        //
        //                         var value = mapping.AttributeValues?
        //                             .FirstOrDefault(v => v.OdooProductAttributeOdooValueId == line.ValueIds);
        //                         if (value == null)
        //                         {
        //                             value = new ProductAttributeValue
        //                             {
        //                                 EnName = line.ValueName,
        //                                 ArName = line.ValueName,
        //                                 OdooProductAttributeOdooValueId = line.ValueIds,
        //                                 Price = 0m
        //                             };
        //                             mapping.AttributeValues ??= new List<ProductAttributeValue>();
        //                             mapping.AttributeValues.Add(value);
        //                         }
        //                     }
        //                 }
        //             }
        //         }
        //
        //         // 7) commit all changes
        //         await _UoW.SaveChangesAsync(false);
        //         return true;
        //     }
        //     catch (Exception ex)
        //     {
        //         // TODO: log exception
        //         return false;
        //     }
        // }

        private async Task<bool> PrepareAttributesFromOdooInDb(List<OdooProductAttributeVM> odooAttrs, string? userId,
            string? ipAddress)
        {
            try
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Info",
                    Message = $"Enter odooAttrs:\n  {JsonConvert.SerializeObject(odooAttrs)}",
                });
                // 1) Build lookup of incoming VMs
                var incomingById = odooAttrs.ToDictionary(vm => vm.OdooId);
                var incomingIds = incomingById.Keys.ToList();

                // 2) Load existing Odoo attributes + their Values
                var existingAttrs = await _UoW.OdooAttributeRepository.GetQuery()
                    .Where(a => incomingIds.Contains(a.OdooId))
                    .Include(a => a.Values)
                    .ToListAsync();
                var existingAttrById = existingAttrs.ToDictionary(a => a.OdooId);

                // 3) Load our ProductAttributes linked to these Odoo IDs
                var productAttrs = await _UoW.ProductAttributeRepository.GetQuery()
                    .Where(p => p.OdooProductAttributeOdooId.HasValue &&
                                incomingIds.Contains(p.OdooProductAttributeOdooId.Value))
                    .Include(p => p.PredefinedValues)
                    .ToListAsync();
                var productAttrByOdooId = productAttrs
                    .Where(p => p.OdooProductAttributeOdooId.HasValue)
                    .ToDictionary(p => p.OdooProductAttributeOdooId!.Value);

                var newPredefinedValues = new List<PredefinedProductAttributeValue>();

                // 4) Update existing attributes + values
                foreach (var vm in odooAttrs)
                {
                    if (existingAttrById.TryGetValue(vm.OdooId, out var dbAttr))
                    {
                        // Update attribute name if changed
                        if (!string.Equals(dbAttr.Name, vm.Name, StringComparison.Ordinal))
                        {
                            dbAttr.Name = vm.Name;
                            _UoW.OdooAttributeRepository.Update(dbAttr);
                        }


                        if (!string.Equals(dbAttr.ArName, vm.ArName, StringComparison.Ordinal))
                        {
                            dbAttr.ArName = vm.ArName ?? vm.Name;
                            _UoW.OdooAttributeRepository.Update(dbAttr);
                        }

                        // Update our ProductAttribute names
                        if (productAttrByOdooId.TryGetValue(vm.OdooId, out var prAttr))
                        {
                            if (prAttr.EnName != vm.Name) prAttr.EnName = vm.Name;
                            if (prAttr.ArName != vm.ArName) prAttr.ArName = vm.ArName ?? vm.Name;
                            _UoW.ProductAttributeRepository.Update(prAttr);
                        }

                        // Process each VM value
                        var existingVals = dbAttr.Values?.ToDictionary(v => v.OdooValueId)
                                           ?? new Dictionary<int, OdooProductAttributeValue>();

                        foreach (var vmVal in vm.Values ?? Enumerable.Empty<OdooProductAttributeValueVM>())
                        {
                            if (existingVals.TryGetValue(vmVal.OdooValueId, out var dbVal))
                            {
                                // Update value name if changed
                                if (!string.Equals(dbVal.Name, vmVal.Name, StringComparison.Ordinal))
                                {
                                    dbVal.Name = vmVal.Name;
                                    _UoW.OdooAttributeValueRepository.Update(dbVal);

                                    // Also update predefined in our system
                                }

                                if (!string.Equals(dbVal.ArName, vmVal.ArName, StringComparison.Ordinal))
                                {
                                    dbVal.ArName = vmVal.ArName ?? vmVal.Name;
                                    _UoW.OdooAttributeValueRepository.Update(dbVal);

                                    // Also update predefined in our system
                                }

                                if (productAttrByOdooId.TryGetValue(vm.OdooId, out var prAttr2))
                                {
                                    var preVal = prAttr2.PredefinedValues?
                                        .FirstOrDefault(pv =>
                                            pv.OdooProductAttributeOdooValueId == vmVal.OdooValueId);
                                    if (preVal != null)
                                    {
                                        if (!string.Equals(preVal.EnName, vmVal.Name, StringComparison.Ordinal))
                                        {
                                            preVal.EnName = vmVal.Name;
                                            preVal.ArName = vmVal.ArName ?? vmVal.Name;
                                            _UoW.PredefinedProductAttributeValueRepository.Update(preVal);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                // New attribute value → add both Odoo and Predefined
                                var newDbVal = new OdooProductAttributeValue
                                {
                                    OdooValueId = vmVal.OdooValueId,
                                    Name = vmVal.Name,
                                    ArName = vmVal.ArName ?? vmVal.Name,
                                    OdooProductAttributeId = dbAttr.Id
                                };
                                dbAttr.Values.Add(newDbVal);

                                if (productAttrByOdooId.TryGetValue(vm.OdooId, out var prAttr3))
                                {
                                    newPredefinedValues.Add(new PredefinedProductAttributeValue
                                    {
                                        OdooProductAttributeOdooValueId = vmVal.OdooValueId,
                                        EnName = vmVal.Name,
                                        ArName = vmVal.ArName ?? vmVal.Name,
                                        ProductAttributeId = prAttr3.Id
                                    });
                                }
                            }
                        }
                    }
                }

                // 5) Insert new Odoo attributes + corresponding ProductAttributes
                var newAttrs = odooAttrs
                    .Where(vm => !existingAttrById.ContainsKey(vm.OdooId))
                    .Select(vm => new OdooProductAttribute
                    {
                        Name = vm.Name,
                        ArName = vm.ArName ?? vm.Name,
                        OdooId = vm.OdooId,
                        Values = vm.Values?.Select(v => new OdooProductAttributeValue
                        {
                            OdooValueId = v.OdooValueId,
                            Name = v.Name,
                            ArName = v.ArName ?? v.Name,
                        }).ToList() ?? new List<OdooProductAttributeValue>()
                    })
                    .ToList();

                if (newAttrs.Any())
                {
                    await _UoW.OdooAttributeRepository.AddRangeAsync(newAttrs);

                    var newProdAttrs = newAttrs.Select(e => new ProductAttribute
                    {
                        EnName = e.Name,
                        ArName = e.Name,
                        OdooProductAttributeOdooId = e.OdooId,
                        PredefinedValues = e.Values.Select(v => new PredefinedProductAttributeValue
                        {
                            OdooProductAttributeOdooValueId = v.OdooValueId,
                            EnName = v.Name,
                            ArName = v.ArName ?? v.Name,
                        }).ToList()
                    }).ToList();

                    await _UoW.ProductAttributeRepository.AddRangeAsync(newProdAttrs);
                }

                // 6) Bulk-add any new predefined values
                if (newPredefinedValues.Any())
                    await _UoW.PredefinedProductAttributeValueRepository.AddRangeAsync(newPredefinedValues);

                // 7) Commit all changes
                await _UoW.SaveChangesAsync(false);

                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Success",
                    Message = $"Success Add odooAttrs:\n  {JsonConvert.SerializeObject(odooAttrs)}",
                });

                return true;
            }
            catch (Exception ex)
            {
                // TODO: log exception
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Error",
                    Message = $"Failed Add odooAttrs:\n  {ex.Message}",
                });
                return false;
            }
        }

        private async Task<bool> PrepareCategoryFromOdooInDb(List<OdooCategoryVM> list, string? userId,
            string? ipAddress)
        {
            try
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Info",
                    Message = $"Enter odooCategories:\n  {JsonConvert.SerializeObject(list)}",
                });

                // 1) Load all existing OdooCategory entities
                var existingOdooCats = await _UoW.OdooCategoryRepository.GetQuery().ToListAsync();
                var byOdooId = existingOdooCats.ToDictionary(c => c.OdooCategoryId);

                // 2) Load all existing local Category entities for these Odoo IDs
                var incomingIds = list.Select(c => c.OdooCategoryId).ToList();
                var incomingParentIds = list.Select(c => c.ParentCategoryId).ToList();
                var existingCats = await _UoW.CategoryRepository.GetQuery()
                    .Where(c => c.OdooCategoryId.HasValue && incomingIds.Contains(c.OdooCategoryId.Value))
                    .ToListAsync();

                var parentCatByOdooId = await _UoW.CategoryRepository.GetQuery()
                    .Where(c => c.OdooCategoryId.HasValue && incomingParentIds.Contains(c.OdooCategoryId.Value))
                    .ToListAsync();

                var catByOdooId = existingCats
                    .Where(c => c.OdooCategoryId.HasValue)
                    .ToDictionary(c => c.OdooCategoryId!.Value);

                bool anythingChanged = false;

                // 3) INSERT MISSING ROOT OdooCategories + local Categories
                var newRoots = list
                    .Where(d => d.ParentCategoryId == null && !byOdooId.ContainsKey(d.OdooCategoryId))
                    .ToList();

                if (newRoots.Any())
                {
                    // Add to OdooCategory
                    var odooEntities = newRoots.Select(d => new OdooCategory
                    {
                        OdooCategoryId = d.OdooCategoryId,
                        Name = d.Name,
                        ArName = d.ArName ?? d.Name,
                        ParentOdooCategoryId = null
                    }).ToList();
                    await _UoW.OdooCategoryRepository.AddRangeAsync(odooEntities);
                    await _UoW.SaveChangesAsync(false);
                    anythingChanged = true;

                    // Update lookup of OdooCategory
                    foreach (var oc in odooEntities)
                        byOdooId[oc.OdooCategoryId] = oc;

                    // Add corresponding local Categories
                    var localCats = odooEntities.Select(d => new Domain.Models.Category.Category
                    {
                        EnName = d.Name,
                        ArName = d.ArName ?? d.Name,
                        EnWebPicture = string.Empty,
                        EnMobilePicture = string.Empty,
                        ArWebPicture = string.Empty,
                        ArMobilePicture = string.Empty,
                        OdooCategoryId = d.OdooCategoryId,
                        ParentCategoryId = null
                    }).ToList();
                    await _UoW.CategoryRepository.AddRangeAsync(localCats);
                    await _UoW.SaveChangesAsync(false);
                    foreach (var lc in localCats)
                        catByOdooId[lc.OdooCategoryId!.Value] = lc;
                }

                // 4) INSERT MISSING CHILDREN level by level
                var pending = list
                    .Where(d => d.ParentCategoryId != null && !byOdooId.ContainsKey(d.OdooCategoryId))
                    .ToList();

                while (pending.Any())
                {
                    var ready = pending
                        .Where(d => byOdooId.ContainsKey(d.ParentCategoryId!.Value))
                        .ToList();

                    if (!ready.Any())
                        throw new InvalidOperationException("Cannot resolve parents for: " +
                                                            string.Join(',', pending.Select(d => d.OdooCategoryId)));

                    // Insert OdooCategory children
                    var odooChildren = ready.Select(d => new OdooCategory
                    {
                        OdooCategoryId = d.OdooCategoryId,
                        Name = d.Name,
                        ArName = d.ArName ?? d.Name,
                        ParentOdooCategoryId = byOdooId[d.ParentCategoryId!.Value].Id
                    }).ToList();
                    await _UoW.OdooCategoryRepository.AddRangeAsync(odooChildren);
                    await _UoW.SaveChangesAsync(false);
                    anythingChanged = true;

                    foreach (var oc in odooChildren)
                        byOdooId[oc.OdooCategoryId] = oc;

                    // Insert local Category children
                    var localChildren = odooChildren.Select(d => new Domain.Models.Category.Category
                    {
                        EnName = d.Name,
                        ArName = d.ArName ?? d.Name,
                        EnWebPicture = string.Empty,
                        EnMobilePicture = string.Empty,
                        ArWebPicture = string.Empty,
                        ArMobilePicture = string.Empty,
                        OdooCategoryId = d.OdooCategoryId,
                        ParentCategoryId =
                            catByOdooId[list.First(x => x.OdooCategoryId == d.OdooCategoryId).ParentCategoryId!.Value]
                                .Id
                    }).ToList();
                    await _UoW.CategoryRepository.AddRangeAsync(localChildren);
                    await _UoW.SaveChangesAsync(false);
                    foreach (var lc in localChildren)
                        catByOdooId[lc.OdooCategoryId!.Value] = lc;

                    pending.RemoveAll(d => ready.Contains(d));
                }

                // 5) UPDATE EXISTING ENTITIES (rename/re-parent)
                foreach (var dto in list)
                {
                    // OdooCategory update
                    var odooEntity = byOdooId[dto.OdooCategoryId];
                    int? desiredOdooParent = dto.ParentCategoryId.HasValue
                        ? byOdooId[dto.ParentCategoryId.Value].Id
                        : (int?)null;

                    if (odooEntity.Name != dto.Name || odooEntity.ArName != dto.ArName ||
                        odooEntity.ParentOdooCategoryId != desiredOdooParent)
                    {
                        odooEntity.Name = dto.Name;
                        odooEntity.ArName = dto.ArName ?? dto.Name;
                        odooEntity.ParentOdooCategoryId = desiredOdooParent;
                        _UoW.OdooCategoryRepository.Update(odooEntity);
                        anythingChanged = true;
                    }

                    // local Category update
                    if (catByOdooId.TryGetValue(dto.OdooCategoryId, out var cat))
                    {
                        bool catChanged = false;
                        if (cat.EnName != dto.Name)
                        {
                            cat.EnName = dto.Name;
                            catChanged = true;
                        }

                        if (cat.ArName != dto.Name)
                        {
                            cat.ArName = dto?.ArName ?? dto.Name;
                            catChanged = true;
                        }

                        int? desiredCatParent = dto.ParentCategoryId.HasValue
                            ? parentCatByOdooId.FirstOrDefault(e => e.OdooCategoryId == dto.ParentCategoryId.Value)?.Id
                            : (int?)null;

                        if (cat.ParentCategoryId != desiredCatParent)
                        {
                            cat.ParentCategoryId = desiredCatParent;
                            catChanged = true;
                        }

                        if (catChanged)
                        {
                            _UoW.CategoryRepository.Update(cat);
                            anythingChanged = true;
                        }
                    }
                }

                // 6) final commit
                if (anythingChanged)
                    await _UoW.SaveChangesAsync(false);

                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Success",
                    Message = $"Success Add odooCategories:\n  {JsonConvert.SerializeObject(list)}",
                });
                return true;
            }
            catch (Exception ex)
            {
                // TODO: log ex

                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Error",
                    Message = $"Failed Add odooCategories:\n  {ex.Message}",
                });
                return false;
            }
        }

        #endregion


        #region Datatables

        public async Task<JqueryDataTablesPagedResults<OdooProductDTVM>> GetProductsDataTableAsync(
            JqueryDataTablesParameters table)
        {
            string? searchQuery = table.Search.Value?.ToLower();

            var result = await _UoW.OdooProductRepository.GetDataTableProjectionAsync<OdooProductDTVM>(
                query: query =>
                {
                    query = query.Where(e =>
                        (searchQuery == null || e.Name.Contains(searchQuery) || e.ArName.Contains(searchQuery) ||
                         e.CategoryName.Contains(searchQuery)) &&
                        !e.Deleted);
                    return query.OrderByDescending(e => e.Id);
                },
                table: table,
                config: _mapper.ConfigurationProvider
            );

            return result;
        }

        public async Task<JqueryDataTablesPagedResults<OdooProductVariantDTVM>> GetProductVariantsDataTableAsync(
            JqueryDataTablesParameters table, int odooProductId)
        {
            string? searchQuery = table.Search.Value?.ToLower();

            var result = await _UoW.OdooProductVariantRepository.GetDataTableProjectionAsync<OdooProductVariantDTVM>(
                query: query =>
                {
                    query = query.Where(e => e.OdooProductId == odooProductId
                                             && (searchQuery == null
                                                 || e.Description.Contains(searchQuery)
                                                 || (e.Price != null && e.Price.Value.ToString() == searchQuery)
                                                 || (e.SKU.Contains(searchQuery))
                                                 || (e.QTY != null && e.QTY.Value.ToString() == searchQuery)
                                             )
                                             && !e.Deleted);
                    return query.OrderByDescending(e => e.Id);
                },
                table: table,
                config: _mapper.ConfigurationProvider
            );

            return result;
        }

        public async Task<JqueryDataTablesPagedResults<OdooProductVariantLineDTVM>>
            GetProductVariantLinesDataTableAsync(JqueryDataTablesParameters table, int odooProductId, int variantId)
        {
            string? searchQuery = table.Search.Value?.ToLower();

            var result = await _UoW.OdooProductVariantLineRepository
                .GetDataTableProjectionAsync<OdooProductVariantLineDTVM>(
                    query: query =>
                    {
                        query = query.Where(e => e.OdooProductVariantId == variantId
                                                 && (searchQuery == null
                                                     || e.AttributeName.Contains(searchQuery)
                                                     || (e.LineId.ToString() == searchQuery)
                                                     || (e.ValueName.Contains(searchQuery))
                                                 )
                                                 && !e.Deleted);
                        return query.OrderByDescending(e => e.Id);
                    },
                    table: table,
                    config: _mapper.ConfigurationProvider
                );

            return result;
        }

        public async Task<JqueryDataTablesPagedResults<OdooCategoryDTVM>> GetCategoriesDataTableAsync(
            JqueryDataTablesParameters table)
        {
            string? searchQuery = table.Search.Value?.ToLower();

            var result = await _UoW.OdooCategoryRepository.GetDataTableProjectionAsync<OdooCategoryDTVM>(
                query: query =>
                {
                    query = query.Where(e =>
                        (searchQuery == null || e.Name.ToLower().Contains(searchQuery) ||
                         e.ArName.ToLower().Contains(searchQuery) ||
                         e.ParentOdooCategory.Name.ToLower().Contains(searchQuery) ||
                         e.ParentOdooCategory.ArName.ToLower().Contains(searchQuery)) && !e.Deleted);
                    return query.OrderByDescending(e => e.Id);
                },
                table: table,
                config: _mapper.ConfigurationProvider
            );

            return result;
        }


        public async Task<JqueryDataTablesPagedResults<OdooShippingMethodDTVM>> GetShippingMethodsDataTableAsync(
            JqueryDataTablesParameters table)
        {
            string? searchQuery = table.Search.Value?.ToLower();

            var result = await _UoW.OdooShippingMethodRepository.GetDataTableProjectionAsync<OdooShippingMethodDTVM>(
                query: query =>
                {
                    query = query.Where(e =>
                        (searchQuery == null || e.Name.ToLower().Contains(searchQuery) ||
                         e.ArName.ToLower().Contains(searchQuery) ||
                         e.FixedPrice.ToString().Contains(searchQuery)) && !e.Deleted);
                    return query.OrderByDescending(e => e.Id);
                },
                table: table,
                config: _mapper.ConfigurationProvider
            );

            return result;
        }

        [AutomaticRetry(Attempts = 0, OnAttemptsExceeded = AttemptsExceededAction.Fail)]
        public async Task<bool> UpdateProductsPictureFromOdooInDB_API(string? userId, string? ipAddress,
            int? odooProductId = null)
        {
            try
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Error",
                    Message = "start UpdateProductsPictureFromOdooInDB_API",
                });

                var products = await _UoW.ProductRepository.GetQuery()
                    .Where(e => (odooProductId == null || e.OdooProductId == odooProductId) && !e.NoOdooPicture &&
                                e.OdooProductId != null)
                    .Take(20)
                    .ToListAsync();

                if (!products.Any())
                    return true;


                var listOfProductGallery = new List<ProductGallery>();
                if (products.Any())
                {
                    var itemChanges = 0;
                    foreach (var product in products)
                    {
                        var token = await Login();
                        if (token != null)
                        {
                            var query = token + $"&product_id={product.OdooProductId}&type=1&image_num=0";
                            var result = await OdooHttpClientStream("/api/product/image", HttpMethod.Get,
                                "application/json", null, query);


                            try
                            {
                                if (!result.Item1)
                                {
                                    await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                                    {
                                        IpAddress = ipAddress,
                                        UserId = userId,
                                        Type = "Error",
                                        Message =
                                            $"failed UpdateProductsPictureFromOdooInDB_API odooId: {product.OdooProductId} - productId: {product.Id}",
                                    });
                                    product.Picture = null;
                                    product.NoOdooPicture = true;
                                    product.UpdateOdooPictureDate = DateTime.UtcNow;
                                    _UoW.ProductRepository.Update(product);
                                    itemChanges += 1;
                                    continue;
                                }

                                if (result.Item2 == null)
                                {
                                    product.NoOdooPicture = true;
                                    _UoW.ProductRepository.Update(product);
                                    itemChanges += 1;
                                    continue;
                                }

                                // 6. build a unique key under uploads/images/
                                var fileName = $"{product.OdooProductId}_{Guid.NewGuid().ToString()}.png";
                                var key = Config.AWSImagePath + fileName;
                                var fileUploaded = await HelperMethods.PutObjectWithBytes(result.Item2, "image/png",
                                    key, Config.AWSBucketAssets);

                                if (fileUploaded)
                                {
                                    product.Picture = key;
                                    product.NoOdooPicture = true;
                                    product.UpdateOdooPictureDate = Extantion.AddUtcTime();
                                    _UoW.ProductRepository.Update(product);
                                    itemChanges += 1;
                                }
                            }
                            catch (Exception e)
                            {
                            }


                            for (int i = 1; i <= 4; i++)
                            {
                                try
                                {
                                    var queryMedia = token + $"&product_id={product.OdooProductId}&type=1&image_num={i}";
                                    var mediaResult = await OdooHttpClientStream("/api/product/image", HttpMethod.Get,
                                        "application/json", null, queryMedia);
                                    if (mediaResult.Item1 && mediaResult.Item2 != null)
                                    {
                                        // 6. build a unique key under uploads/images/
                                        var mediaFileName = $"{product.OdooProductId}_{Guid.NewGuid().ToString()}.png";
                                        var mediaKey = Config.AWSImagePath + mediaFileName;
                                        var mediaFileUploaded = await HelperMethods.PutObjectWithBytes(mediaResult.Item2,
                                            "image/png", mediaKey, Config.AWSBucketAssets);

                                        if (mediaFileUploaded)
                                        {

                                            listOfProductGallery.Add(new ProductGallery()
                                            {
                                                ProductId = product.Id,
                                                Picture = mediaKey
                                            });
                                            itemChanges += 1;
                                        }
                                    }

                                }
                                catch (Exception e)
                                {
                                    Console.WriteLine(e);
                                }
                            }

                            if (listOfProductGallery.Any())
                            {
                                var oldMedia = await _UoW.ProductGalleryRepository.GetQuery().Where(e => e.ProductId == product.Id).ToListAsync();
                                oldMedia.ForEach(e => e.Deleted = true);

                                await _UoW.ProductGalleryRepository.AddRangeAsync(listOfProductGallery);

                            }

                        }
                    }

                    if (itemChanges > 0)
                    {

                        await _UoW.SaveChangesAsync(false);
                        await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                        {
                            IpAddress = ipAddress,
                            UserId = userId,
                            Type = "Error",
                            Message = "Success UpdateProductsPictureFromOdooInDB_API",
                        });
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Error",
                    Message = $"Failed UpdateProductsPictureFromOdooInDB_API:\n  {e.Message}",
                });
                return false;
            }

            return false;
        }

        public async Task<bool> UpdateShippingMethodFromOdooInDB_API(OdooShippingMethodVM model, string? userId,
            string? ipAddress)
        {
            try
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Error",
                    Message = "start UpdateShippingMethodFromOdooInDB_API",
                });

                var existShippingMethod = await _UoW.OdooShippingMethodRepository.GetQuery()
                    .Where(e => e.OdooShippingId == model.OdooShippingId).FirstOrDefaultAsync();

                if (existShippingMethod != null)
                {
                    existShippingMethod.Name = model.Name;
                    existShippingMethod.ArName = model.ArName;
                    existShippingMethod.FixedPrice = model.FixedPrice;
                    _UoW.OdooShippingMethodRepository.Update(existShippingMethod);
                }
                else
                {
                    await _UoW.OdooShippingMethodRepository.AddAsync(new OdooShippingMethod
                    {
                        Name = model.Name,
                        ArName = model.ArName,
                        FixedPrice = model.FixedPrice,
                        OdooShippingId = model.OdooShippingId
                    });
                }

                var existCitiesMethod = await _UoW.CityRepository.GetQuery()
                    .Where(e => e.OdooShippingId != null && e.OdooShippingId == model.OdooShippingId)
                    .FirstOrDefaultAsync();


                if (existCitiesMethod != null)
                {
                    if (existCitiesMethod.EnName.ToLower() != model.Name.ToLower())
                    {
                        existCitiesMethod.EnName = model.Name;
                        existCitiesMethod.ArName = model.ArName ?? model.Name;
                    }

                    existCitiesMethod.DeliveryCharge = model.FixedPrice;
                    _UoW.CityRepository.Update(existCitiesMethod);
                }
                else
                {
                    await _UoW.CityRepository.AddAsync(new City
                    {
                        EnName = model.Name,
                        ArName = model.ArName ?? model.Name,
                        DeliveryCharge = model.FixedPrice,
                        OdooShippingId = model.OdooShippingId
                    });
                }

                await _UoW.SaveChangesAsync(false);
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Success",
                    Message = "Success UpdateShippingMethodFromOdooInDB_API",
                });
                return true;
            }
            catch (Exception e)
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Error",
                    Message = $"Failed UpdateShippingMethodFromOdooInDB_API:\n  {e.Message}",
                });
            }

            return false;
        }


        public async Task<bool> UpdateShippingMethodsFromOdooInDB_API(List<OdooShippingMethodVM> model, string? userId,
            string? ipAddress)
        {
            try
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Error",
                    Message = "start list UpdateShippingMethodFromOdooInDB_API",
                });


                var odooIds = model.Select(e => e.OdooShippingId).Distinct().ToHashSet();
                var existShippingMethods = await _UoW.OdooShippingMethodRepository.GetQuery()
                    .Where(e => odooIds.Contains(e.OdooShippingId)).ToListAsync();


                #region Odoo Shipping Methods

                var newShippingMethods =
                    model.Where(e => !existShippingMethods.Any(x => x.OdooShippingId == e.OdooShippingId)).ToList();
                if (existShippingMethods.Any())
                {
                    foreach (var existShippingMethod in existShippingMethods)
                    {
                        var odooMethod =
                            model.FirstOrDefault(e => e.OdooShippingId == existShippingMethod.OdooShippingId);
                        if (odooMethod != null)
                        {
                            existShippingMethod.Name = odooMethod.Name;
                            existShippingMethod.ArName = odooMethod.ArName ?? odooMethod.Name;
                            existShippingMethod.FixedPrice = odooMethod.FixedPrice;
                            _UoW.OdooShippingMethodRepository.Update(existShippingMethod);
                        }
                    }
                }
                else
                {
                    foreach (var odooMethod in newShippingMethods)
                    {
                        await _UoW.OdooShippingMethodRepository.AddAsync(new OdooShippingMethod
                        {
                            Name = odooMethod.Name,
                            ArName = odooMethod.ArName ?? odooMethod.Name,
                            FixedPrice = odooMethod.FixedPrice,
                            OdooShippingId = odooMethod.OdooShippingId
                        });
                    }
                }

                #endregion

                #region Covery Cities Methods

                var existCitiesMethods = await _UoW.CityRepository.GetQuery()
                    .Where(e => e.OdooShippingId != null && odooIds.Contains((int)e.OdooShippingId)).ToListAsync();


                var newCitiesMethods =
                    model.Where(e => !existCitiesMethods.Any(x => x.OdooShippingId == e.OdooShippingId)).ToList();

                if (existCitiesMethods.Any())
                {
                    foreach (var existCitiesMethod in existCitiesMethods)
                    {
                        var odooMethod =
                            model.FirstOrDefault(e => e.OdooShippingId == existCitiesMethod.OdooShippingId);
                        if (odooMethod != null)
                        {
                            if (existCitiesMethod.EnName.ToLower() != odooMethod.Name.ToLower())
                            {
                                existCitiesMethod.EnName = odooMethod.Name;
                                existCitiesMethod.ArName = odooMethod.ArName ?? odooMethod.Name;
                            }

                            existCitiesMethod.DeliveryCharge = odooMethod.FixedPrice;
                            _UoW.CityRepository.Update(existCitiesMethod);
                        }
                    }
                }
                else
                {
                    foreach (var odooMethod in newCitiesMethods)
                    {
                        await _UoW.CityRepository.AddAsync(new City
                        {
                            EnName = odooMethod.Name,
                            ArName = odooMethod.ArName ?? odooMethod.Name,
                            DeliveryCharge = odooMethod.FixedPrice,
                            OdooShippingId = odooMethod.OdooShippingId
                        });
                    }
                }

                #endregion

                await _UoW.SaveChangesAsync(false);
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Success",
                    Message = "Success list UpdateShippingMethodFromOdooInDB_API",
                });
                return true;
            }
            catch (Exception e)
            {
                await _odooTransaction.AddOdooTransactionAsync(new OdooTransactionAddViewModel()
                {
                    IpAddress = ipAddress,
                    UserId = userId,
                    Type = "Error",
                    Message = $"Failed list UpdateShippingMethodFromOdooInDB_API:\n  {e.Message}",
                });
            }

            return false;
        }


        public async Task<JqueryDataTablesPagedResults<OdooProductAttributeDTVM>> GetAttributesDataTableAsync(
            JqueryDataTablesParameters table)
        {
            string? searchQuery = table.Search.Value?.ToLower();

            var result = await _UoW.OdooAttributeRepository.GetDataTableProjectionAsync<OdooProductAttributeDTVM>(
                query: query =>
                {
                    query = query.Where(e =>
                        (searchQuery == null || e.Name.Contains(searchQuery) || e.ArName.Contains(searchQuery)) &&
                        !e.Deleted);
                    return query.OrderByDescending(e => e.Id);
                },
                table: table,
                config: _mapper.ConfigurationProvider
            );

            return result;
        }

        public async Task<JqueryDataTablesPagedResults<OdooProductAttributeValueDTVM>> GetAttributeValuesDataTableAsync(
            JqueryDataTablesParameters table, int id)
        {
            string? searchQuery = table.Search.Value?.ToLower();

            var result = await _UoW.OdooAttributeValueRepository
                .GetDataTableProjectionAsync<OdooProductAttributeValueDTVM>(
                    query: query =>
                    {
                        query = query.Where(e =>
                            e.OdooProductAttributeId == id && (searchQuery == null || e.ArName.Contains(searchQuery) ||
                                                               e.Name.Contains(searchQuery)) &&
                            !e.Deleted);
                        return query.OrderByDescending(e => e.Id);
                    },
                    table: table,
                    config: _mapper.ConfigurationProvider
                );

            return result;
        }

        #endregion


        public async Task PushSQSNotification(OperationType type)
        {
            switch (type)
            {
                case OperationType.PushProductSQS:

                    var products = await ResendProductsToOdooAsync();

                    if (products == null || products.Any())
                    {
                        await products.ForEachAsync(async e =>
                        {
                            var message = JsonSerializer.Serialize(e);
                            await SendSQS(message, OperationType.AddProduct);
                        });
                    }

                    break;

                case OperationType.PushCategorySQS:

                    var cateogories = await ResendCategoriesToOdooAsync();

                    if (cateogories == null || cateogories.Any())
                    {
                        await cateogories.ForEachAsync(async e =>
                        {
                            var message = JsonSerializer.Serialize(e);
                            await SendSQS(message, OperationType.AddCategory);
                        });
                    }

                    break;

                case OperationType.PushWarehouseSQS:

                    var warehouses = await ResendWarehousesToOdooAsync();

                    if (warehouses == null || warehouses.Any())
                    {
                        await warehouses.ForEachAsync(async e =>
                        {
                            var message = JsonSerializer.Serialize(e);
                            await SendSQS(message, OperationType.AddWarehouse);
                        });
                    }

                    break;

                case OperationType.PushUserSQS:

                    var users = await ResendUsersToOdooAsync();
                    if (users == null || users.Any())
                    {
                        await users.ForEachAsync(async e =>
                        {
                            var message = JsonSerializer.Serialize(e);
                            await SendSQS(message, OperationType.AddUser);
                        });
                    }


                    break;
            }
        }


        #region Resend

        private async Task<List<OdooProduct>?> ResendProductsToOdooAsync()
        {
            return await _UoW.ProductRepository.GetQuery().Where(e => !e.Deleted && !e.Hidden &&
                                                                      (e.OdooProductId == null || e.OdooProductId == 0))
                .ProjectTo<OdooProduct>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        private async Task<List<OdooCategory>?> ResendCategoriesToOdooAsync()
        {
            return await _UoW.CategoryRepository.GetQuery().Where(e => !e.Deleted && !e.Hidden &&
                                                                       (e.OdooCategoryId == null ||
                                                                        e.OdooCategoryId == 0))
                .ProjectTo<OdooCategory>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        private async Task<List<OdooWarehouse>?> ResendWarehousesToOdooAsync()
        {
            return await _UoW.WarehouseyRepository.GetQuery().Where(e => !e.Deleted && !e.Hidden &&
                                                                         (e.OdooWarehouseId == null ||
                                                                          e.OdooWarehouseId == 0))
                .ProjectTo<OdooWarehouse>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        private async Task<List<OdooUser>?> ResendUsersToOdooAsync()
        {
            return await _UoW.WarehouseyRepository.GetQuery().Where(e => !e.Deleted && !e.Hidden &&
                                                                         (e.OdooWarehouseId == null ||
                                                                          e.OdooWarehouseId == 0))
                .ProjectTo<OdooUser>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        #endregion
    }
}