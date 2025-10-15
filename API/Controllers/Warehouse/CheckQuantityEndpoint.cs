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

namespace API.Controllers.Warehouse;

[ApiVersion("1.0")]
[Route("/v{version:apiVersion}/checkquantity")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class CheckQuantityEndpoint : EndpointBaseAsync.WithRequest<OdooWarehouseProductVariantWithQuantityVM>.WithResult<ActionResult<APIResponse<object>>>
{
    readonly IOdooService _odooService;
    readonly IHttpContextAccessor _httpContextAccessor;


    public CheckQuantityEndpoint(IOdooService odooService, IHttpContextAccessor httpContextAccessor)
    {
        _odooService = odooService;
        _httpContextAccessor = httpContextAccessor;
    }

    [HttpPost]
    [CheckModelState]
    public override async Task<ActionResult<APIResponse<object>>> HandleAsync([FromBody] OdooWarehouseProductVariantWithQuantityVM request, CancellationToken cancellationToken = default)
    {
        var userId = HelperMethods.GetUserId(User);
        var ipAddress = HelperMethods.GetIpAddress(_httpContextAccessor);
        
        var result = await _odooService.CheckWarehouseProductVariantWithQuantities_API(new List<OdooWarehouseProductVariantWithQuantityVM>(){request}, userId, ipAddress);

        var response = new APIResponse<object>
        {
            Result = result.Any() ? APIStatus.Success.DisplayName() : APIStatus.Failed.DisplayName(),
            Msg = !result.Any() ? "Failed to check the variant quantity":null,
            Data = result
        };
        
        if (result.Count == 0)
            return BadRequest(response);

        return Ok(response);
    }

    

}