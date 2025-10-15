using Application.Service.Interface;
using Application.ViewModels;
using Ardalis.ApiEndpoints;
using Asp.Versioning;
using Data.Service;
using Domain.Models;
using Domain.Models.NotificationHandlerVM;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


namespace API.Controllers.Cart;

[ApiVersion("1.0")]
[Route("/v{version:apiVersion}/cleancart")]
public class StaleCartCleanupEndpoint : EndpointBaseAsync.WithoutRequest.WithResult<IActionResult>
{
    private readonly ICartService _cartService;
    private readonly ILogService _logService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IHttpContextAccessor _httpContext;

    public StaleCartCleanupEndpoint(ICartService cartService, ILogService logService, UserManager<ApplicationUser> userManager, IHttpContextAccessor httpContext)
    {
        _cartService = cartService;
        _logService = logService;
        _userManager = userManager;
        _httpContext = httpContext;
    }

    [HttpPost]
    [AllowAnonymous]
    public override async Task<IActionResult> HandleAsync(CancellationToken cancellationToken = default)
    {
        await _logService.AddLogAsync(new LogAddViewModel()
        {
            ApplicationUserId = Config.GetUserId(_httpContext, _userManager),
            IpAddress = Config.GetIpAddress(_httpContext),
            Table = ControllerContext.ActionDescriptor.ControllerName,
            Action = ControllerContext.ActionDescriptor.ActionName,
            Details = $"Start Clean Carts",
        });

        var result = await _cartService.DeleteInactiveCartsAsync();

        await _logService.AddLogAsync(new LogAddViewModel()
        {
            ApplicationUserId = Config.GetUserId(_httpContext, _userManager),
            IpAddress = Config.GetIpAddress(_httpContext),
            Table = ControllerContext.ActionDescriptor.ControllerName,
            Action = ControllerContext.ActionDescriptor.ActionName,
            Details = $"End Clean Carts",
        });
        return Ok(new APIResponse
        {
            Result = result ? APIStatus.Success.DisplayName() : APIStatus.Failed.DisplayName(),
        });
    }
}
