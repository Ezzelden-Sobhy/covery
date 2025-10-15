

namespace Application.Service.Interface
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string host, int? port, bool ssl, string emailSender, string password, string email, string subject, string message, string fromName, string fromEmail);
        Task ReceiveEmailsAsync(string host, int port, bool ssl, string emailSender, string password, string subject, string message, string fromEmail, string fromName);
    }
}
