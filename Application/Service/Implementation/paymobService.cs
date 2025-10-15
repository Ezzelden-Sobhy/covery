using Application.Service.Interface;
using Data.Context;
using Data.Service;
using Domain.Models;
using Domain.Models.NotificationHandlerVM;
using Domain.Models.Order;
using Domain.Models.Paymob;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using RestSharp;
using System.Security.Cryptography;
using System.Text;

namespace Application.Service.Implementation;

public class paymobService : IPaymobService
{
    private readonly ILogService _logService;
    private readonly IHttpContextAccessor _httpContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IOrderService _orderService;
    private readonly IConfigurationService _configurationService;
    private readonly WriteDbContext _context;
    private readonly ISMSMisrService _misrService;
    private readonly IEmailService _emailService;

    public paymobService(ILogService logService, IHttpContextAccessor httpContextAccessor, UserManager<ApplicationUser> userManager, IOrderService orderService, WriteDbContext writeDbContext, IConfigurationService configurationService, IEmailService emailService, ISMSMisrService sMSMisrService)
    {
        _logService = logService;
        _httpContext = httpContextAccessor;
        _userManager = userManager;
        _orderService = orderService;
        _context = writeDbContext;
        _configurationService = configurationService;
        _emailService = emailService;
        _misrService = sMSMisrService;

    }
    public async Task AddAsync(PaymobCallback model)
    {
        try
        {
            await _context.AddAsync(model);
            await _context.SaveChangesAsync();
        }
        catch
        {
        }

    }
    public async Task<PaymentIntentionResponse> CreatePaymentIntention(Order order, PaymentType paymentType, PaymobConfiguration config)
    {
        // Validate
        if (order == null || order.OrderItems == null || !order.OrderItems.Any())
            return new PaymentIntentionResponse();

        if (config == null || string.IsNullOrWhiteSpace(config.PaymobSecretKey) || string.IsNullOrWhiteSpace(config.PaymobPublicKey) || string.IsNullOrWhiteSpace(config.PaymobApiKey))
            return new PaymentIntentionResponse();

        var integrationId = GetIntegrationId(paymentType, config);
        if (integrationId == 0)
            return new PaymentIntentionResponse();

        bool priceIncludedTax = await _configurationService.AddTaxToProduct();
        var fullName = order.CreatedBy?.UserInfo?.FullName ?? "Guest";
        var nameParts = fullName.Split(' ');
        var firstName = nameParts.FirstOrDefault() ?? "Guest";
        var lastName = nameParts.LastOrDefault() ?? "User";
        var email = order.Email ?? "";

        var itemList = order.OrderItems.Select(item => new PaymobItemIntention
        {
            name = $"{item.OrderId}_{item.Id}",
            amount = item.Price * Config.CentsPound,
            description = $"{item.Price}_{item.Quantity}_{item.OrderId}_{item.Id}",
            quantity = item.Quantity
        }).ToList();

        if (order.DiscountAmount > 0)
        {
            itemList.Add(new PaymobItemIntention
            {
                name = "Discount",
                amount = (int)(-order.DiscountAmount * Config.CentsPound),
                description = "Order Discount",
                quantity = 1
            });
        }

        if (order.DeliveryPrice > 0)
        {
            itemList.Add(new PaymobItemIntention
            {
                name = "Delivery",
                amount = (int)(order.DeliveryPrice * Config.CentsPound),
                description = "Shipping Fee",
                quantity = 1
            });
        }

        if (!priceIncludedTax && order.VAT > 0)
        {
            itemList.Add(new PaymobItemIntention
            {
                name = "VAT",
                amount = (int)(order.VAT * Config.CentsPound),
                description = "Tax",
                quantity = 1
            });
        }

        var paymentBody = new CreatePaymentIntentionRequest
        {
            amount = order.GrandTotal * Config.CentsPound,
            currency = Config.PaymobCurrency,
            payment_methods = new object[] { integrationId },
            items = itemList,
            billing_data = new PaymobBillingDataRequest
            {
                apartment = Config.PaymobDummyInput,
                first_name = firstName,
                last_name = lastName,
                street = order.Id.ToString(),
                building = order.CreatedBy?.OdooCustomerId.ToString() ?? "0",
                phone_number = order.CreatedBy?.UserInfo?.Mobile ?? order.GuestMobile,
                country = Config.Country,
                email = email,
                floor = Config.PaymobDummyInput,
                state = Config.PaymobDummyInput
            },
            customer = new CustomerInfo
            {
                first_name = firstName,
                last_name = lastName,
                email = email,
                Extras = new CustomeExtras { re = 22 }
            },
            Extras = new CreationExtras { ee = 22 },
            special_reference = order.Id.ToString(),
            expiration = config.PaymobExpiration

        };

        var client = new RestClient(Config.PaymobAPIUrl);
        var request = new RestRequest("/v1/intention/", Method.Post);
        request.AddHeader("Authorization", $"Token {config.PaymobSecretKey}");
        request.AddHeader("Content-Type", "application/json");

        var body = System.Text.Json.JsonSerializer.Serialize(paymentBody);
        request.AddStringBody(body, DataFormat.Json);
        await PaymentLogAsync("Payment Intention Request (Order)", body, order.Id);
        var response = await client.ExecuteAsync(request);
        if (response != null && response.IsSuccessStatusCode && response.ResponseStatus == ResponseStatus.Completed)
        {
            var result = System.Text.Json.JsonSerializer.Deserialize<PaymentIntentionResponse>(response.Content);
            await PaymentLogAsync("Payment Intention Response (Order)", response.Content!, order.Id);
            if (result != null)
                return result;
        }

        await PaymentLogAsync("Payment Intention Error", response?.ErrorMessage ?? "Unknown error", order.Id);
        return new PaymentIntentionResponse();
    }


    public async Task ProcessedCallback(string hmac, PaymobCallback model)
    {

        string callbackDetails = JsonConvert.SerializeObject(model);
        await PaymentLogAsync("Payment Callback Response", $"Payment Callback Response / {model?.obj?.order.id}", model?.obj?.order.id);

        try
        {
            if (!IsValidCallback(model))
            {
                await PaymentLogAsync("Invalid Callback Structure", callbackDetails);
                return;
            }
            var systemHmac = await _configurationService.GetPaymobConfigurationAsync();
            if (systemHmac == null || string.IsNullOrEmpty(systemHmac.PaymobHMAC))
            {
                await PaymentLogAsync("HMAC Configuration Missing", callbackDetails);
                return;
            }
            bool checkHmac = CheckHmac(hmac, model, systemHmac.PaymobHMAC);
            if (!checkHmac)
            {
                await PaymentLogAsync("HMAC Verification Failed", callbackDetails);
                return;
            }

            int orderId = ExtractOrderId(model);
            if (orderId <= 0)
            {
                await PaymentLogAsync("Invalid Order ID", callbackDetails);
                return;
            }

            //Get order
            var order = await _orderService.GetOrderForCallback(orderId);
            if (order == null)
            {
                await PaymentLogAsync("Order Not Found", callbackDetails, orderId);
                return;
            }

            if (order.PaymentStatus == PaymentStatus.Paid)
            {
                await PaymentLogAsync("Payment Already Processed", callbackDetails, orderId);
                return;
            }

            //Process payment result
            if (IsPaymentSuccessful(model?.obj))
            {
                await _orderService.ProcessSuccessfulPayment(order, model);
                try
                {
                    await SendPaymentNotification(order);
                    await PaymentLogAsync("Notification Sent", $"Payment notification sent for order {order.Id}", order.Id);
                }
                catch (Exception notificationEx)
                {
                    await PaymentLogAsync("Notification Failed", $"Failed to send notification for order {order.Id}: {notificationEx.Message}", order.Id);
                }

                await PaymentLogAsync("Payment Processed Successfully", "Payment Processed Successfully", order.Id);
            }
            else
            {
                await _orderService.ProcessFailedPayment(order, model);
                await PaymentLogAsync("Payment Failed", "Payment Failed", order.Id);
            }

            model.OrderId = order.Id;
            await AddAsync(model);
        }


        catch (Exception ex)
        {
            await PaymentLogAsync("Callback Processing Error", $"{callbackDetails}\nError: {ex.Message}");
        }

    }

    #region Utility Methods
    private async Task PaymentLogAsync(string action, string details, int? orderId = null)
    {
        await _logService.AddLogAsync(new LogAddViewModel
        {
            ApplicationUserId = Config.GetUserId(_httpContext, _userManager),
            IpAddress = Config.GetIpAddress(_httpContext),
            Action = action,
            Table = orderId != null ? $"{action} {orderId}" : action,
            Details = details,
        });
    }

    private static int GetIntegrationId(PaymentType type, PaymobConfiguration config)
    {
        return type switch
        {
            PaymentType.CreditCard => config.PaymobCardIntegrationId,
            PaymentType.MobileWallet => config.PaymobMobileWalletIntegrationId,
            PaymentType.VaLU => config.PaymobVaLUIntegrationId,
            PaymentType.ApplePay => config.PaymobApplePayIntegrationId,
            PaymentType.Cash => config.PaymobCashIntegrationId,
            _ => 0
        };
    }
    private bool IsValidCallback(PaymobCallback model)
    {
        return model?.obj?.order?.shipping_data != null &&
               !string.IsNullOrEmpty(model.obj.order.shipping_data.street);
    }
    private int ExtractOrderId(PaymobCallback model)
    {
        return int.TryParse(model.obj.order.shipping_data.street, out int parsedOrderId)
            ? parsedOrderId : 0;
    }
    private bool IsPaymentSuccessful(Obj paymentObj)
    {
        return paymentObj.success &&
               !paymentObj.is_voided &&
               !paymentObj.error_occured &&
               !paymentObj.pending;
    }
    private bool IsPaymentFailed(Obj paymentObj)
    {
        return !paymentObj.success || paymentObj.is_voided || paymentObj.error_occured;
    }
    private static bool CheckHmac(string hmac, PaymobCallback model, string systemHmac)
    {
        try
        {
            if (string.IsNullOrEmpty(hmac) || model?.obj == null)
                return false;

            var concatenatedString = ProcessTransactionCallback(model);
            var calculatedHmac = CalculateHMAC(concatenatedString, systemHmac);
            var checkHmac = calculatedHmac.Equals(hmac);
            return checkHmac;

        }
        catch
        {
            return false;
        }
    }
    private static bool ConstantTimeEquals(string a, string b)
    {
        if (a.Length != b.Length)
            return false;

        int result = 0;
        for (int i = 0; i < a.Length; i++)
        {
            result |= a[i] ^ b[i];
        }
        return result == 0;
    }
    private static string CalculateHMAC(string concatenatedString, string systemHmac)
    {
        byte[] keyBytes = Encoding.UTF8.GetBytes(systemHmac);
        byte[] concatenatedBytes = Encoding.UTF8.GetBytes(concatenatedString);
        using HMACSHA512 hmac = new(keyBytes);
        byte[] hashBytes = hmac.ComputeHash(concatenatedBytes);
        return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
    }
    public static string ProcessTransactionCallback(PaymobCallback callback)
    {
        // Specify keys to sort
        var keysToSort = new List<string>
        {
            "amount_cents",
            "created_at",
            "currency",
            "error_occured",
            "has_parent_transaction",
            "obj.id",
            "integration_id",
            "is_3d_secure",
            "is_auth",
            "is_capture",
            "is_refunded",
            "is_standalone_payment",
            "is_voided",
            "order.id",
            "owner",
            "pending",
            "source_data.pan",
            "source_data.sub_type",
            "source_data.type",
            "success"
        };

        // Concatenate values of specified keys
        var concatenatedValues = new StringBuilder();
        foreach (var key in keysToSort)
        {
            var value = GetValueByKey(callback, key);
            if (value != null)
            {
                if (value is bool boolValue)
                {
                    // Convert boolean value to lowercase string representation
                    concatenatedValues.Append(boolValue.ToString().ToLower());
                }
                else
                {
                    concatenatedValues.Append(value);
                }
            }
        }

        return concatenatedValues.ToString();
    }

    private static object? GetValueByKey(PaymobCallback callback, string key)
    {
        return key switch
        {
            "amount_cents" => callback!.obj!.amount_cents,
            "created_at" => callback!.obj!.created_at,
            "currency" => callback!.obj!.currency,
            "error_occured" => callback!.obj!.error_occured,
            "has_parent_transaction" => callback!.obj!.has_parent_transaction,
            "obj.id" => callback!.obj!.id,
            "integration_id" => callback!.obj!.integration_id,
            "is_3d_secure" => callback!.obj!.is_3d_secure,
            "is_auth" => callback!.obj!.is_auth,
            "is_capture" => callback!.obj!.is_capture,
            "is_refunded" => callback!.obj!.is_refunded,
            "is_standalone_payment" => callback!.obj!.is_standalone_payment,
            "is_voided" => callback!.obj!.is_voided,
            "order.id" => callback!.obj!.order!.id,
            "owner" => callback!.obj!.owner,
            "pending" => callback!.obj!.pending,
            "source_data.pan" => callback!.obj!.source_data!.pan,
            "source_data.sub_type" => callback!.obj!.source_data!.sub_type,
            "source_data.type" => callback!.obj!.source_data!.type,
            "success" => callback!.obj!.success,
            _ => null,
        };
    }
    private async Task SendPaymentNotification(Order order)
    {
        if (order.CreatedBy != null)
        {
            if (order.CreatedBy.EmailConfirmed && !string.IsNullOrEmpty(order.Email))
            {
                await _emailService.SendEmailForPayment(order.Email, order);
                return;
            }

            if (order.CreatedBy.UserInfo?.ConfirmedMobile == true &&
                !string.IsNullOrEmpty(order.GuestMobile))
            {
                string smsMessage = $"Payment successful! Order #{order.Id} for {order.GrandTotal.ToString("F2")} " +
                               $"via {order.PaymentType.DisplayName()} on " +
                               $"{Extantion.AddUtcTime().AddHours(3):MMMM dd, yyyy 'at' hh:mm tt}. Thank you!";

                await _misrService.SendMessageSMSAsync(order.GuestMobile!, smsMessage);
                return;
            }
        }

    }


    #endregion
}