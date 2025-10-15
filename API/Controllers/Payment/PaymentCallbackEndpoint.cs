using Application.Service.Interface;
using Asp.Versioning;
using Data.Service;
using Domain.Models;
using Domain.Models.NotificationHandlerVM;
using Domain.Models.Paymob;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Payment;


[ApiVersion("1.0")]
[Route("/v{version:apiVersion}/paymentCallback")]
[ApiController]
public class PaymentCallbackEndpoint : Controller
{
    private readonly IPaymobService _paymobService;
    private readonly ILogService _logService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IHttpContextAccessor _httpContext;
    public PaymentCallbackEndpoint(IPaymobService paymobService, ILogService logService, IHttpContextAccessor httpContextAccessor, UserManager<ApplicationUser> userManager)
    {
        _paymobService = paymobService;
        _logService = logService;
        _httpContext = httpContextAccessor;
        _userManager = userManager;
    }
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> PaymentCallback([FromQuery] string hmac, [FromBody] PaymobCallback model)
    {
        try
        {
            await _logService.AddLogAsync(new LogAddViewModel()
            {
                ApplicationUserId = Config.GetUserId(_httpContext, _userManager),
                IpAddress = Config.GetIpAddress(_httpContext),
                Table = ControllerContext.ActionDescriptor.ControllerName,
                Action = ControllerContext.ActionDescriptor.ActionName,
                Details = $"Start Callback Endpoint",
            });
            await _paymobService.ProcessedCallback(hmac, model);
            return Ok();
        }
        catch (Exception ex)
        {
            await _logService.AddLogAsync(new LogAddViewModel()
            {
                ApplicationUserId = Config.GetUserId(_httpContext, _userManager),
                IpAddress = Config.GetIpAddress(_httpContext),
                Table = ControllerContext.ActionDescriptor.ControllerName,
                Action = ControllerContext.ActionDescriptor.ActionName,
                Details = $"Callback Error{ex.Message}",
            });
            return Ok();
        }
    }


}
