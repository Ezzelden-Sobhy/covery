using Application.Service.Interface;
using Domain.Models.Order;

namespace Application.Service.Implementation.PaymentStrategy;

public class VaLUPaymentStrategy : BasePaymentStrategy
{
    public VaLUPaymentStrategy(IPaymobService paymobService, IConfigurationService configurationService)
        : base(paymobService, configurationService, PaymentType.VaLU) { }
}
