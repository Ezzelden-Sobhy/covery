using Application.Service.Helpers;
using Application.Service.Interface;
using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using Domain.Models;
using IoC.Services;
using Asp.Versioning;
using Application.ViewModels;
using Domain.Models.OdooVM;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace API.Controllers.Product;

[ApiVersion("1.0")]
[Route("/v{version:apiVersion}/updatereturnordercreditline")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class UpdateReturnOrderCreditLineEndpoint : EndpointBaseAsync.WithRequest<OdooUpdateReturnOrderCreditLineVM>.WithResult<ActionResult<APIResponse<object>>>
{
    readonly IReturnOrderService _returnOrderService;
    readonly IHttpContextAccessor _httpContextAccessor;


    public UpdateReturnOrderCreditLineEndpoint( IHttpContextAccessor httpContextAccessor, IReturnOrderService returnOrderService)
    {
        _httpContextAccessor = httpContextAccessor;
        _returnOrderService = returnOrderService;
    }

    [HttpPost]
    [CheckModelState]
    public override async Task<ActionResult<APIResponse<object>>> HandleAsync([FromBody] OdooUpdateReturnOrderCreditLineVM request, CancellationToken cancellationToken = default)
    {
        var userId = HelperMethods.GetUserId(User);
        var ipAddress = HelperMethods.GetIpAddress(_httpContextAccessor);
        var result = await _returnOrderService.UpdateOrderCreditNoteStatus_API(request, userId, ipAddress);

        var response = new APIResponse<object>
        {
            Result = result ? APIStatus.Success.DisplayName() : APIStatus.Failed.DisplayName(),
            Msg = result == false ? "Failed to update the order status":null
        };
        
        
        if (!result)
            return BadRequest(response);

        return Ok(response);
    }

    

}