using Application.Service.Helpers;
using Application.Service.Interface;
using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Domain.Models;
using IoC.Services;
using Asp.Versioning;
using Application.DTO.User;
using Application.ViewModels;
using Application.ViewModels.Logins;

namespace API.Controllers.Auth;

[ApiVersion("1.0")]
[Route("/v{version:apiVersion}/login")]
public class LoginEndpoint : EndpointBaseAsync.WithRequest<LoginApiViewModel>.WithResult<ActionResult<APIResponse<UserReadDto>>>
{
    readonly IUserService _userService;
    readonly ITokenService _tokenService;
    private readonly IStringLocalizer<IoC.SharedResource> _localizer;

    public LoginEndpoint( IUserService userService, ITokenService tokenService,  IStringLocalizer<IoC.SharedResource> localizer)
    {
        _userService = userService;
        _tokenService = tokenService;
        _localizer = localizer;
    }

    [HttpPost]
    [AllowAnonymous]
    [CheckModelState]
    public override async Task<ActionResult<APIResponse<UserReadDto>>> HandleAsync([FromBody] LoginApiViewModel request, CancellationToken cancellationToken = default)
    {

        var client = await GetClient(Request);
        if (client == null)
            return new APIResponse<UserReadDto> { Result = APIStatus.Failed.DisplayName() };

        string lang = HelperMethods.GetLanguage(Request);
        var result = await _userService.LoginUserAPIAsync(request, lang, client);


        var response =  new APIResponse<UserReadDto>
        {
            Result = result.Succeeded ? APIStatus.Success.DisplayName() : APIStatus.Failed.DisplayName(),
            Msg = !result.Succeeded && !string.IsNullOrWhiteSpace(result.Msg) ? _localizer[result.Msg] : string.Empty,
            Data = result.Data
        };
        
        
        if (!result.Succeeded)
            return BadRequest(response);

        return Ok(response);
    }


    private async Task<ApiClient?> GetClient(HttpRequest request)
    {
        var clientId = string.IsNullOrEmpty(request.Headers["clientId"]) ? "" : request.Headers["clientId"].ToString();
        var clientToken = string.IsNullOrEmpty(request.Headers["clientToken"]) ? "" : request.Headers["clientToken"].ToString();
        if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientToken))
        {
            return null;
        }
        return await _tokenService.GetClient(clientId, clientToken);
    }




}