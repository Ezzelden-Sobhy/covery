using Application.Service.Interface.PaymentStrategy;
using Domain.Models.Order;
using Microsoft.Extensions.DependencyInjection;


namespace Application.Service.Implementation.PaymentStrategy;

public class PaymentStrategyFactory : IPaymentStrategyFactory
{
    private readonly IServiceProvider _serviceProvider;
    public PaymentStrategyFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    public IPaymentStrategy GetPaymentStrategy(PaymentType paymentType)
    {
        return paymentType switch
        {
            PaymentType.Cash => _serviceProvider.GetRequiredService<CashPaymentStrategy>(),
            PaymentType.CreditCard => _serviceProvider.GetRequiredService<CreditCardPaymentStrategy>(),
            PaymentType.MobileWallet => _serviceProvider.GetRequiredService<MobileWalletPaymentStrategy>(),
            PaymentType.VaLU => _serviceProvider.GetRequiredService<VaLUPaymentStrategy>(),
            PaymentType.ApplePay => _serviceProvider.GetRequiredService<ApplePayPaymentStrategy>(),
            _ => throw new NotImplementedException($"Payment type {paymentType} is not supported."),
        };
    }
}
