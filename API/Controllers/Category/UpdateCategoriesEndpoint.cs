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

namespace API.Controllers.Category;

[ApiVersion("1.0")]
[Route("/v{version:apiVersion}/updatecategories")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class UpdateCategoriesEndpoint : EndpointBaseAsync.WithRequest<List<OdooCategoryVM>>.WithResult<ActionResult<APIResponse<object>>>
{
    readonly IOdooService _odooService;
    readonly IHttpContextAccessor _httpContextAccessor;

    public UpdateCategoriesEndpoint(IOdooService odooService, IHttpContextAccessor httpContextAccessor)
    {
        _odooService = odooService;
        _httpContextAccessor = httpContextAccessor;
    }

    [HttpPost]
    [CheckModelState]
    public override async Task<ActionResult<APIResponse<object>>> HandleAsync([FromBody] List<OdooCategoryVM> request, CancellationToken cancellationToken = default)
    {
        var userId = HelperMethods.GetUserId(User);
        var ipAddress = HelperMethods.GetIpAddress(_httpContextAccessor);
        var result = await _odooService.UpdateCategoriesFromOdooInDB_API(request, userId, ipAddress);

        var response = new APIResponse<object>
        {
            Result = result ? APIStatus.Success.DisplayName() : APIStatus.Failed.DisplayName(),
            Msg = result == false ? "Failed to update the categories":null
        };
        
        if (!result)
            return BadRequest(response);

        return Ok(response);
    }

    

}