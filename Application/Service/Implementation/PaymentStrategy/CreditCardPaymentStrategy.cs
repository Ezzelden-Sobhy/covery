using Application.Service.Interface;
using Domain.Models.Order;

namespace Application.Service.Implementation.PaymentStrategy;

public class CreditCardPaymentStrategy : BasePaymentStrategy
{
    public CreditCardPaymentStrategy(IPaymobService paymobService, IConfigurationService configurationService)
        : base(paymobService, configurationService, PaymentType.CreditCard) { }
}
