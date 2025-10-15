using Application.Service.Interface;
using Application.ViewModels.SMS;
using Data.Service;
using Domain.Models;
using Domain.Models.NotificationHandlerVM;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.Text;
using System.Text.Json;

namespace Application.Service.Implementation;

public class SMSMisrServise : ISMSMisrService
{
    private readonly IConfigurationService _configurationService;
    private readonly ILogService _logService;
    private readonly IHttpContextAccessor _httpContext;
    private readonly UserManager<ApplicationUser> _userManager;

    public SMSMisrServise(IConfigurationService configurationService, ILogService logService, IHttpContextAccessor httpContextAccessor, UserManager<ApplicationUser> userManager)
    {
        _configurationService = configurationService;
        _logService = logService;
        _httpContext = httpContextAccessor;
        _userManager = userManager;
    }

    public async Task<bool> SendOTPViaSMSAsync(string mobileNumber, string code, string language = "en")
    {
        var logDetails = new StringBuilder();
        logDetails.AppendLine($"[SMS Misr] Attempting to send OTP to {mobileNumber}");

        try
        {
            var config = await _configurationService.GetSmsMisrConfigurationAsync();
            if (config == null)
            {
                logDetails.AppendLine("Failed: SMS Misr configuration is not available (null).");
                await LogSmsAttempt(logDetails.ToString());
                return false;
            }

            if (!config.EnableVerification)
            {
                logDetails.AppendLine("Failed: SMS Misr verification is disabled.");
                await LogSmsAttempt(logDetails.ToString());
                return false;
            }

            // Validate required fields
            var missingFields = new List<string>();

            if (string.IsNullOrWhiteSpace(config.BaseUrl)) missingFields.Add(nameof(config.BaseUrl));
            if (string.IsNullOrWhiteSpace(config.Username)) missingFields.Add(nameof(config.Username));
            if (string.IsNullOrWhiteSpace(config.Password)) missingFields.Add(nameof(config.Password));
            if (config.Environment == SmsMisrEnvironment.Live && string.IsNullOrWhiteSpace(config.Sender))
                missingFields.Add(nameof(config.Sender));
            if (config.Environment == SmsMisrEnvironment.Test && string.IsNullOrWhiteSpace(config.SenderTest))
                missingFields.Add(nameof(config.SenderTest));
            if (string.IsNullOrWhiteSpace(config.EnTemplateToken)) missingFields.Add(nameof(config.EnTemplateToken));
            if (string.IsNullOrWhiteSpace(config.ArTemplateToken)) missingFields.Add(nameof(config.ArTemplateToken));

            if (missingFields.Count > 0)
            {
                logDetails.AppendLine($"Failed: Missing required configuration values: {string.Join(", ", missingFields)}");
                await LogSmsAttempt(logDetails.ToString());
                return false;
            }

            // 2. Determine environment and sender
            var environment = ((int)config.Environment).ToString();
            var sender = config.Environment == SmsMisrEnvironment.Live
                ? config.Sender
                : config.SenderTest;

            var templateToken = language.ToLower() == "ar"
                ? config.ArTemplateToken
                : config.EnTemplateToken;

            // Proceed with request
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Post, config.BaseUrl);
            var collection = new List<KeyValuePair<string, string>>();
            collection.Add(new("environment", environment));
            collection.Add(new("username", config.Username));
            collection.Add(new("password", config.Password));
            collection.Add(new("sender", sender));
            collection.Add(new("mobile", mobileNumber));
            collection.Add(new("template", templateToken));
            collection.Add(new("otp", code));

            var content = new FormUrlEncodedContent(collection);
            var requestPayload = await content.ReadAsStringAsync();
            logDetails.AppendLine($"Request Payload: {requestPayload}");
            logDetails.AppendLine("Sending HTTP request to SMS Misr API...");

            request.Content = content;
            var response = await client.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            logDetails.AppendLine($"HTTP Status: {response.StatusCode}");
            logDetails.AppendLine($"Response Body: {responseContent}");

            // Parse response
            SMSMisrResponse? apiResponse = null;
            try
            {
                if (!string.IsNullOrEmpty(responseContent))
                {
                    apiResponse = JsonSerializer.Deserialize<SMSMisrResponse>(responseContent);
                }
            }
            catch (JsonException jsonEx)
            {
                logDetails.AppendLine($"JSON Deserialization Error: {jsonEx.Message}");
            }

            bool isSuccess = SmsMisrErrorCodes.IsSuccess(apiResponse?.Code ?? "");

            if (isSuccess)
            {
                logDetails.AppendLine($"SUCCESS: OTP sent. SMSID={apiResponse?.SMSID}, Cost={apiResponse?.Cost}");
            }
            else
            {
                string errorCode = apiResponse?.Code ?? "unknown";
                string message = SmsMisrErrorCodes.GetErrorMessage(errorCode);
                logDetails.AppendLine($"FAILED: Error Code {errorCode} - {message}");
            }

            await LogSmsAttempt(logDetails.ToString());
            return isSuccess;
        }
        catch (Exception ex)
        {
            logDetails.AppendLine($"EXCEPTION: {ex.GetType().Name} - {ex.Message}");
            logDetails.AppendLine($"Stack: {ex.StackTrace}");
            await LogSmsAttempt(logDetails.ToString());
            return false;
        }
    }
    private async Task LogSmsAttempt(string details)
    {
        await _logService.AddLogAsync(new LogAddViewModel
        {
            ApplicationUserId = Config.GetUserId(_httpContext, _userManager),
            IpAddress = Config.GetIpAddress(_httpContext),
            Table = "SmsService",
            Action = "SendOTPViaSMSAsync",
            Details = details,
        });
    }

    public async Task<bool> SendMessageSMSAsync(string mobileNumber, string message)
    {
        var logDetails = new StringBuilder();
        logDetails.AppendLine($"[SMS Misr] Send Message to {mobileNumber}");

        try
        {
            var config = await _configurationService.GetSmsMisrConfigurationAsync();
            if (config == null)
            {
                logDetails.AppendLine("Failed: SMS Misr configuration is not available (null).");
                await LogSmsAttempt(logDetails.ToString());
                return false;
            }

            if (!config.EnableVerification)
            {
                logDetails.AppendLine("Failed: SMS Misr verification is disabled.");
                await LogSmsAttempt(logDetails.ToString());
                return false;
            }

            // Validate required fields
            var missingFields = new List<string>();

            if (string.IsNullOrWhiteSpace(config.BaseUrl)) missingFields.Add(nameof(config.BaseUrl));
            if (string.IsNullOrWhiteSpace(config.Username)) missingFields.Add(nameof(config.Username));
            if (string.IsNullOrWhiteSpace(config.Password)) missingFields.Add(nameof(config.Password));
            if (config.Environment == SmsMisrEnvironment.Live && string.IsNullOrWhiteSpace(config.Sender))
                missingFields.Add(nameof(config.Sender));
            if (config.Environment == SmsMisrEnvironment.Test && string.IsNullOrWhiteSpace(config.SenderTest))
                missingFields.Add(nameof(config.SenderTest));

            if (missingFields.Count > 0)
            {
                logDetails.AppendLine($"Failed: Missing required configuration values: {string.Join(", ", missingFields)}");
                await LogSmsAttempt(logDetails.ToString());
                return false;
            }

            // 2. Determine environment and sender
            var environment = ((int)config.Environment).ToString();
            var sender = config.Environment == SmsMisrEnvironment.Live
                ? config.Sender
                : config.SenderTest;

            // Proceed with request
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Post, "https://smsmisr.com/api/SMS/"); var collection = new List<KeyValuePair<string, string>>();
            collection.Add(new("environment", environment));
            collection.Add(new("username", config.Username));
            collection.Add(new("password", config.Password));
            collection.Add(new("sender", sender));
            collection.Add(new("mobile", mobileNumber));
            collection.Add(new("language", "1"));
            collection.Add(new("message", message));
            collection.Add(new("DelayUntil", "202509121230"));


            var content = new FormUrlEncodedContent(collection);
            var requestPayload = await content.ReadAsStringAsync();
            logDetails.AppendLine($"Request Payload: {requestPayload}");
            logDetails.AppendLine("Sending HTTP request to SMS Misr API...");

            request.Content = content;
            var response = await client.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            logDetails.AppendLine($"HTTP Status: {response.StatusCode}");
            logDetails.AppendLine($"Response Body: {responseContent}");

            // Parse response
            SMSMisrResponse? apiResponse = null;
            try
            {
                if (!string.IsNullOrEmpty(responseContent))
                {
                    apiResponse = JsonSerializer.Deserialize<SMSMisrResponse>(responseContent);
                }
            }
            catch (JsonException jsonEx)
            {
                logDetails.AppendLine($"JSON Deserialization Error: {jsonEx.Message}");
            }

            bool isSuccess = SmsMisrErrorCodes.IsSuccess(apiResponse?.Code ?? "");

            if (isSuccess)
            {
                logDetails.AppendLine($"SUCCESS:  sent. SMSID={apiResponse?.SMSID}, Cost={apiResponse?.Cost}");
            }
            else
            {
                string errorCode = apiResponse?.Code ?? "unknown";
                string mess = SmsMisrErrorCodes.GetErrorMessage(errorCode);
                logDetails.AppendLine($"FAILED: Error  {errorCode} - {mess}");
            }

            await LogSmsAttempt(logDetails.ToString());
            return isSuccess;
        }
        catch (Exception ex)
        {
            logDetails.AppendLine($"EXCEPTION: {ex.GetType().Name} - {ex.Message}");
            logDetails.AppendLine($"Stack: {ex.StackTrace}");
            await LogSmsAttempt(logDetails.ToString());
            return false;
        }
    }

}
