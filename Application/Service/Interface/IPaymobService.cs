using Domain.Models;
using Domain.Models.Order;
using Domain.Models.Paymob;

namespace Application.Service.Interface;

public interface IPaymobService
{
    Task<PaymentIntentionResponse> CreatePaymentIntention(Order order, PaymentType paymentType, PaymobConfiguration config);
    Task ProcessedCallback(string hmac, PaymobCallback model);
}