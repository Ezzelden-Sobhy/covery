using Application.Service.Interface;
using Data.Service;
using Domain.Models;
using Domain.Models.NotificationHandlerVM;
using Domain.Models.Paymob;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml.Drawing;
using System.Security.Cryptography;
using System.Text;

namespace Front.Controllers;

public class PaymentController : Controller
{
    private readonly IConfigurationService _configurationService;
    private readonly ILogService _logService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IHttpContextAccessor _httpContext;
    public PaymentController(IConfigurationService configurationService, ILogService logService, UserManager<ApplicationUser> userManager, IHttpContextAccessor httpContext)
    {
        _configurationService = configurationService;
        _logService = logService;
        _userManager = userManager;
        _httpContext = httpContext;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> PaymentResponse([FromQuery] PaymentResult model)
    {
        try
        {
            var missingFields = ValidateRequiredFields(Request.Query);
            if (missingFields.Any())
            {
                await LogAsync($"Missing required fields: {string.Join(", ", missingFields)}");
                return RedirectToFailedPayment();
            }

            var concatenated = BuildConcatenatedString(Request.Query);

            var paymobConfig = await _configurationService.GetPaymobConfigurationAsync();
            if (string.IsNullOrEmpty(paymobConfig?.PaymobHMAC))
            {
                await LogAsync("Paymob HMAC secret key is missing or invalid.");
                return RedirectToFailedPayment();
            }

            // Validate HMAC
            var receivedHmac = model.hmac;
            var calculatedHmac = CalculateHMAC512(concatenated, paymobConfig.PaymobHMAC);

            if (!receivedHmac.Equals(calculatedHmac, StringComparison.OrdinalIgnoreCase))
            {
                await LogAsync($"HMAC validation failed. Received: {receivedHmac}, Calculated: {calculatedHmac}");
                return RedirectToFailedPayment();
            }

            // Evaluate payment result
            if (model.success == true && model.is_voided != true && model.error_occured != true)
            {
                await LogAsync($"Payment successful for order: {model.merchant_order_id}");
                if (int.TryParse(model.merchant_order_id, out int orderId))
                {
                    TempData["ConfirmedOrderId"] = orderId;
                }
                return RedirectToAction("Index", "Success", new { language = "en" });
            }
            else
            {
                await LogAsync($"Payment failed - Success: {model.success}, Voided: {model.is_voided}, Error: {model.error_occured}");
                return RedirectToFailedPayment();
            }
        }
        catch (Exception ex)
        {
            await LogAsync($"Exception in PaymentResponse: {ex}");
            return RedirectToFailedPayment();
        }
    }

    private static readonly string[] RequiredFields = new[]
{
    "amount_cents",
    "created_at",
    "currency",
    "error_occured",
    "has_parent_transaction",
    "id",
    "integration_id",
    "is_3d_secure",
    "is_auth",
    "is_capture",
    "is_refunded",
    "is_standalone_payment",
    "is_voided",
    "order",
    "owner",
    "pending",
    "source_data.pan",
    "source_data.sub_type",
    "source_data.type",
    "success"
};

    private List<string> ValidateRequiredFields(IQueryCollection query)
    {
        var missing = new List<string>();
        foreach (var field in RequiredFields)
        {
            if (!query.ContainsKey(field) || string.IsNullOrEmpty(query[field]))
            {
                missing.Add(field);
            }
        }
        return missing;
    }

    private string BuildConcatenatedString(IQueryCollection query)
    {
        var sb = new StringBuilder();
        foreach (var field in RequiredFields)
        {
            sb.Append(query[field]); // Safe because we validated presence above
        }
        return sb.ToString();
    }

    public static string CalculateHMAC512(string data, string secretKey)
    {
        if (string.IsNullOrEmpty(secretKey))
            throw new ArgumentException("Secret key cannot be null or empty.", nameof(secretKey));

        using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(secretKey));
        var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
    }


    private async Task LogAsync(string details)
    {
        try
        {
            var logEntry = new LogAddViewModel
            {
                ApplicationUserId = Config.GetUserId(_httpContext, _userManager),
                IpAddress = Config.GetIpAddress(_httpContext),
                Table = ControllerContext.ActionDescriptor.ControllerName,
                Action = ControllerContext.ActionDescriptor.ActionName,
                Details = details,
            };

            await _logService.AddLogAsync(logEntry);
        }
        catch (Exception ex)
        {
        }
    }
    private IActionResult RedirectToFailedPayment()
    {
        return RedirectToAction("FailedPayment", "Failed", new { language = "en" });
    }


}
