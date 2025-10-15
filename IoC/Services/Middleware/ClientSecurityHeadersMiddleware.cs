using Application.Service.Interface;
using Application.ViewModels;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace IoC.Services.Middleware
{
    public static class ClientSecurityHeadersMiddleware
    {

        public static void UseClientSecurity(this IApplicationBuilder builder)
        {
            builder.UseMiddleware<ClientSecurityHeaders>();
        }
    }

    public class ClientSecurityHeaders
    {
        private RequestDelegate _requestDelegate;
        public ClientSecurityHeaders(RequestDelegate next)
        {
            _requestDelegate = next;
        }

        public async Task Invoke(HttpContext context, IHostingEnvironment hostingEnviroment)
        {
            var endpoint = context.GetEndpoint();
            bool hasAllowAnonymous = endpoint?.Metadata?.GetMetadata<IAllowAnonymous>() != null;
            if (!hasAllowAnonymous
                && !context.Request.Path.Value.Contains("/hc")
                && !context.Request.Path.Value.Contains("/disconnect")
                && !context.Request.Path.Value.Contains("/connect")
                && !context.Request.Path.Value.Contains("/assets/")
                && !context.Request.Path.Value.Contains("/v1/Scan")
                && !context.Request.Path.Value.Contains("/v1/getEmployeesByNumbers")
                && !context.Request.Path.Value.Contains("/scim/v2")
                && !context.Request.Path.Value.Contains("/scim/v2/ServiceProviderConfig")
                && !context.Request.Path.Value.Contains("/v1/paymentCallback")

                )
            {
                var clientRepository = context.RequestServices.GetRequiredService<IApiClientService>();
                if (clientRepository == null)
                    throw new Exception("service TokenService required");
                
                var clientId = string.IsNullOrEmpty(context.Request.Headers["clientId"]) ? "" : context.Request.Headers["clientId"].ToString();
                var clientToken = string.IsNullOrEmpty(context.Request.Headers["clientToken"]) ? "" : context.Request.Headers["clientToken"].ToString();
                
                if (!await IsValidTicketMXClient(clientId, clientToken, clientRepository))
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsJsonAsync<APIResponse>(new APIResponse { Result = APIStatus.Failed.DisplayName(), Msg = "User isn't permitted" });
                }
                else
                {
                    await _requestDelegate.Invoke(context);
                }
            }
            else
            {
                await _requestDelegate.Invoke(context);
            }
        }
        
        private async Task<bool> IsValidTicketMXClient(string clientId, string clientToken,IApiClientService clientRepository)
        {
            return  await clientRepository.CheckValidClient(clientId, clientToken,  null);
        }
    }
}