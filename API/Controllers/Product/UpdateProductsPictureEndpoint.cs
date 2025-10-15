using Application.Service.Helpers;
using Application.Service.Interface;
using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using IoC.Services;
using Asp.Versioning;
using Application.ViewModels;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace API.Controllers.Product;

[ApiVersion("1.0")]
[Route("/v{version:apiVersion}/updateproductspicture")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class UpdateProductsPictureEndpoint : EndpointBaseAsync.WithoutRequest.WithResult<ActionResult<APIResponse<object>>>
{
    readonly IOdooService _odooService;
    readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IBackgroundJobClient _backgroundJobClient;


    public UpdateProductsPictureEndpoint(IOdooService odooService, IHttpContextAccessor httpContextAccessor, IBackgroundJobClient backgroundJobClient)
    {
        _odooService = odooService;
        _httpContextAccessor = httpContextAccessor;
        _backgroundJobClient = backgroundJobClient;
    }

    [HttpPost]
    [CheckModelState]
    [AllowAnonymous]
    public override async Task<ActionResult<APIResponse<object>>> HandleAsync( CancellationToken cancellationToken = default)
    {
        var userId = HelperMethods.GetUserId(User);
        var ipAddress = HelperMethods.GetIpAddress(_httpContextAccessor);

        _backgroundJobClient.Enqueue<IOdooService>(service => service.UpdateProductsPictureFromOdooInDB_API(userId, ipAddress, null));

        return Ok();
    }

    

}