using Application.Service.Interface;
using Domain.Models.Order;

namespace Application.Service.Implementation.PaymentStrategy;

public class ApplePayPaymentStrategy : BasePaymentStrategy
{
    public ApplePayPaymentStrategy(IPaymobService paymobService, IConfigurationService configurationService)
        : base(paymobService, configurationService, PaymentType.ApplePay) { }
}