
using Domain.Models.Order;

namespace Application.Service.Interface;

public interface IEmailService
{
    Task SendOTPEmail(string email, string otp ,string lang = "en");
    Task SendEmailForPayment(string email, Order order, string lang = "en");
}