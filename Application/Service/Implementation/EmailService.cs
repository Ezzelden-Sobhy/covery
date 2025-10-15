using Application.Service.Interface;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.Order;

namespace Application.Service.Implementation;

public class EmailService : IEmailService
{
    private readonly IEmailSender _emailSender;
    private readonly IConfigurationService _configurationService;
    private readonly IBlockService _blockService;
    public EmailService(IEmailSender emailSender, IConfigurationService configurationService, IBlockService blockService)
    {
        _emailSender = emailSender;
        _configurationService = configurationService;
        _blockService = blockService;
    }
    public async Task SendOTPEmail(string email, string otp, string lang = "en")
    {
        var config = await _configurationService.GetFirstConfigurationAsync();
        if (config?.DefaultEmail != null && config.EmailSender != null)
        {
            var block = await _blockService.GetLightBlock(BlockType.SendOTP, "en");

            var emailMessage = block.Content.Replace("%otp_code%", otp);

            await _emailSender.SendEmailAsync(
                host: config.Host,
                port: config.Port,
                ssl: config.UseSSL,
                emailSender: config.EmailSender,
                password: config.PasswordEmailSender,
                email: email,
                subject: block.Name ?? "Your Login OTP",
                message: emailMessage ?? $"Your OTP for login is: {otp}. It is valid for 10 minutes.",
                fromName: block.Name ?? "Your Login OTP",
                fromEmail: config.EmailSender
            );

        }
    }

    public async Task SendEmailForPayment(string email, Order order, string lang = "en")
    {
        var config = await _configurationService.GetFirstConfigurationAsync();
        if (config?.DefaultEmail != null && config.EmailSender != null)
        {
            var block = await _blockService.GetLightBlock(BlockType.NotifyUserForPayment, "en");

            var emailMessage = block.Content
             .Replace("%order_id%", order.Id.ToString())
             .Replace("%name%", order.CreatedBy.UserInfo.FullName ?? "Gest User")
             .Replace("%date%", Extantion.AddUtcTime().AddHours(3).ToString("MMMM dd, yyyy 'at' hh:mm tt"))
             .Replace("%amount%", order.GrandTotal.ToString("F2"))
             .Replace("%payment_method%", order.PaymentType.DisplayName());

            await _emailSender.SendEmailAsync(
                host: config.Host,
                port: config.Port,
                ssl: config.UseSSL,
                emailSender: config.EmailSender,
                password: config.PasswordEmailSender,
                email: email,
                subject: block.Name,
                message: emailMessage,
                fromName: block.Name,
                fromEmail: config.EmailSender
            );

        }
    }

    private string GetPaymentMethodName(PaymentType paymentType)
    {
        return paymentType switch
        {
            PaymentType.Cash => "Cash",
            PaymentType.CreditCard => "Credit Card",
            PaymentType.MobileWallet => "Mobile Wallet",
            PaymentType.VaLU => "VaLU",
            PaymentType.ApplePay => "Apple Pay",
            _ => "Unknown"
        };
    }
}
