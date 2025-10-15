using Domain.Models.Order;


namespace Application.Service.Interface.PaymentStrategy;

public interface IPaymentStrategyFactory
{
    IPaymentStrategy GetPaymentStrategy(PaymentType paymentType);
}