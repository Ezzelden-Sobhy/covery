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

namespace API.Controllers.Attributes;

[ApiVersion("1.0")]
[Route("/v{version:apiVersion}/updateattributes")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class UpdateAttributesEndpoint : EndpointBaseAsync.WithRequest<List<OdooProductAttributeVM>>.WithResult<ActionResult<APIResponse<object>>>
{
    readonly IOdooService _odooService;
    readonly IHttpContextAccessor _httpContextAccessor;

    public UpdateAttributesEndpoint(IOdooService odooService, IHttpContextAccessor httpContextAccessor)
    {
        _odooService = odooService;
        _httpContextAccessor = httpContextAccessor;
    }

    [HttpPost]
    [CheckModelState]
    public override async Task<ActionResult<APIResponse<object>>> HandleAsync([FromBody] List<OdooProductAttributeVM> request, CancellationToken cancellationToken = default)
    {
        var userId = HelperMethods.GetUserId(User);
        var ipAddress = HelperMethods.GetIpAddress(_httpContextAccessor);
        var result = await _odooService.UpdateAttributesFromOdooInDB_API(request, userId, ipAddress);

        var response = new APIResponse<object>
        {
            Result = result ? APIStatus.Success.DisplayName() : APIStatus.Failed.DisplayName(),
            Msg = result == false ? "Failed to update the attributes":null
        };
        
        if (!result)
            return BadRequest(response);

        return Ok(response);
    }

    

}