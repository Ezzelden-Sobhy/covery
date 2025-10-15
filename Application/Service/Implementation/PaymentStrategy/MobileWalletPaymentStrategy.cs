using Application.Service.Interface;
using Domain.Models.Order;

namespace Application.Service.Implementation.PaymentStrategy;

public class MobileWalletPaymentStrategy : BasePaymentStrategy
{
    public MobileWalletPaymentStrategy(IPaymobService paymobService, IConfigurationService configurationService)
        : base(paymobService, configurationService, PaymentType.MobileWallet) { }
}
