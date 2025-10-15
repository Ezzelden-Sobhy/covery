using Application.Service.Interface;
using Application.ViewModels;
using Domain.Models;
using Domain.Models.Order;

namespace Application.Service.Implementation.PaymentStrategy;

public class CashPaymentStrategy : BasePaymentStrategy
{
    public CashPaymentStrategy(IPaymobService paymobService, IConfigurationService configurationService)
        : base(paymobService, configurationService, PaymentType.Cash) { }

    public override async Task<ResponseModel> ProcessPaymentAsync(Order order)
    {

        order.OrderStatus = OrderStatus.Pending;
        order.PaymentStatus = PaymentStatus.NotPaid;
        order.CreatedOnUtc = Extantion.AddUtcTime();
        order.UpdatedOnUtc = Extantion.AddUtcTime();
        order.PaymentType = _paymentType;

        ResponseModel? response = new ResponseModel()
        {
            Result = ResponseStatus.Success.ToString(),
            Succeeded = true,
            Msg = "Cash payment selected. Payment to be made upon delivery."
        };
        return response;
    }
}
