using Application.Service.Interface;
using Application.Service.Interface.PaymentStrategy;
using Application.ViewModels;
using Data.Service;
using Domain.Models;
using Domain.Models.Order;

namespace Application.Service.Implementation.PaymentStrategy;

public abstract class BasePaymentStrategy : IPaymentStrategy
{
    protected readonly IPaymobService _paymobService;
    protected readonly IConfigurationService _configurationService;
    protected readonly PaymentType _paymentType;

    protected BasePaymentStrategy(IPaymobService paymobService, IConfigurationService configurationService, PaymentType paymentType)
    {
        _paymobService = paymobService;
        _configurationService = configurationService;
        _paymentType = paymentType;
    }

    public virtual async Task<ResponseModel> ProcessPaymentAsync(Order order)
    {
        // Common setup
        order.OrderStatus = OrderStatus.Pending;
        order.PaymentStatus = PaymentStatus.NotPaid;
        order.CreatedOnUtc = Extantion.AddUtcTime();
        order.UpdatedOnUtc = Extantion.AddUtcTime();
        order.PaymentType = _paymentType;

        // Validate order
        if (order == null || order.GrandTotal < 0)
            return new ResponseModel { Result = ResponseStatus.Failed.ToString(), Succeeded = false, Msg = "Invalid Order" };

        if (order.GrandTotal == 0)
            return new ResponseModel { Result = ResponseStatus.Success.ToString(), Succeeded = true, Msg = "order Processed Successfully" };

        // Get config with validation
        PaymobConfiguration? config = await _configurationService.GetPaymobConfigurationAsync();
        if (config == null || string.IsNullOrEmpty(config.PaymobSecretKey) || string.IsNullOrEmpty(config.PaymobPublicKey))
            return new ResponseModel { Result = ResponseStatus.Failed.ToString(), Succeeded = false, Msg = "Invalid Config" };

        // Create intention
        var paymentIntentionResponse = await _paymobService.CreatePaymentIntention(order, _paymentType, config);

        if (paymentIntentionResponse == null || string.IsNullOrWhiteSpace(paymentIntentionResponse.client_secret))
            return new ResponseModel { Result = ResponseStatus.Failed.ToString(), Succeeded = false, Msg = "Can not create intention" };
   
        // Generate link
        var link = Config.GetPaymentLinkIntention(paymentIntentionResponse.client_secret, config.PaymobPublicKey);

        return new ResponseModel
        {
            Result = ResponseStatus.Success.ToString(),
            Succeeded = true,
            Link = link,
            Msg = "order Processed Successfully"
        };
    }
}