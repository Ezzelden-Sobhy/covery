using Application.ViewModels;
using Domain.Models.Order;


namespace Application.Service.Interface.PaymentStrategy;

public interface IPaymentStrategy
{
    Task<ResponseModel> ProcessPaymentAsync(Order order);
}
