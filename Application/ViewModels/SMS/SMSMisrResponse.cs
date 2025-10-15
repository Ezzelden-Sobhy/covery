
namespace Application.ViewModels.SMS;

public class SMSMisrResponse
{
    public string? Code { get; set; }
    public string? SMSID { get; set; }
    public string? Cost { get; set; }
}

public static class SmsMisrErrorCodes
{
    public const string Success = "4901";
    public const string InvalidCredentials = "4903";
    public const string InvalidSender = "4904";
    public const string InvalidMobile = "4905";
    public const string InsufficientCredit = "4906";
    public const string ServerUpdating = "4907";
    public const string InvalidOTP = "4908";
    public const string InvalidTemplateToken = "4909";
    public const string InvalidEnvironment = "4912";

    public static string GetErrorMessage(string code)
    {
        return code switch
        {
            Success => "SMS sent successfully",
            InvalidCredentials => "Invalid username/password",
            InvalidSender => "Invalid sender",
            InvalidMobile => "Invalid mobile number",
            InsufficientCredit => "Insufficient credit",
            ServerUpdating => "Server is updating, please try again later",
            InvalidOTP => "Invalid OTP code",
            InvalidTemplateToken => "Invalid template token",
            InvalidEnvironment => "Invalid environment",
            _ => $"Unknown error code: {code}"
        };
    }

    public static bool IsSuccess(string code) => code == Success;
}