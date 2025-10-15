using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Application.Service.Interface
{
    public interface ITokenService
    {
        string GenerateAccessToken(IEnumerable<Claim> claims, int expiryMinutes = 0);
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);

        string GenerateRefreshToken();
        
        Task<ApiClient?> GetClient(string clientId, string clientToken);


    }
}
