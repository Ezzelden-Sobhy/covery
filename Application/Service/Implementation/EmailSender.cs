using Application.Service.Interface;
using Application.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace Application.Service.Implementation
{
    public class EmailSender : IEmailSender
    {
        public EmailSender(IOptions<AuthMessageSenderOptions> optionsAccessor, IWebHostEnvironment env)
        {
            _env = env;
            Options = optionsAccessor.Value;
        }
        private AuthMessageSenderOptions Options { get; } //set only via Secret Manager
        private IWebHostEnvironment _env { get; } //set only via Secret Manager

        public Task SendEmailAsync(string host, int? port, bool ssl, string emailSender, string password, string email, string subject, string message, string fromName, string fromEmail)
        {
            return Execute(host, port, ssl, emailSender, password, subject, message, email, fromName, fromEmail);
        }
        private async Task Execute(string host, int? port, bool ssl, string emailSender, string password, string subject, string message, string emails, string fromName, string fromEmail)
        {
            try
            {
                SmtpClient client = new SmtpClient(host)
                {
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(emailSender, password),
                    Port = port!.Value,//587,
                    EnableSsl = ssl
                };

                MailMessage mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail, fromName),
                    Subject = subject,
                    Body = message,
                    IsBodyHtml = true,
                    SubjectEncoding = System.Text.Encoding.UTF8,
                    BodyEncoding = System.Text.Encoding.UTF8,
                };
                if (!string.IsNullOrEmpty(emails))
                {
                    foreach (var email in emails.Split(','))
                    {
                        mailMessage.To.Add(new MailAddress(email));
                    }
                }
                await client.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                //throw new ApplicationException($"Failed to send email: {ex.Message}", ex);
            }
        }

        public Task ReceiveEmailsAsync(string host, int port, bool ssl, string emailSender, string password, string subject , string message, string fromEmail, string fromName)
        {
            return  ExecuteIncomingEmail(host, port, ssl, emailSender, password, password,message, fromEmail, fromName);
        }

        private async Task ExecuteIncomingEmail(string host, int port, bool ssl, string emailSender, string password, string subject, string message, string fromEmail, string fromName)
        {
            using (var client = new SmtpClient())
            {
                client.Host = host;
                client.Port = port;
                client.EnableSsl = ssl;
                client.Credentials = new NetworkCredential(emailSender , password);

                // Create email message - Use authenticated email as From address
                var mailMessage = new MailMessage
                {
                    From = new MailAddress(emailSender, fromName),
                    Subject = subject,
                    Body = message,
                    IsBodyHtml = true,
                    SubjectEncoding = System.Text.Encoding.UTF8,
                    BodyEncoding = System.Text.Encoding.UTF8,
                };

                mailMessage.To.Add(emailSender);
                mailMessage.ReplyToList.Add(new MailAddress(fromEmail, fromName));

                try
                {
                    await client.SendMailAsync(mailMessage);
                }
                catch (SmtpException ex)
                {
                    throw new ApplicationException($"Failed to send email: {ex.StatusCode}", ex);
                }
            }
        }

    }
}
