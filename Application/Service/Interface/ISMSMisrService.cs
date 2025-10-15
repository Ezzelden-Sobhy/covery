
namespace Application.Service.Interface;

public interface ISMSMisrService
{
    Task<bool> SendOTPViaSMSAsync(string mobileNumber, string code, string language = "en");
    Task<bool> SendMessageSMSAsync(string mobileNumber, string message);
}
