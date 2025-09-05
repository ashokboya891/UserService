using UserService.DatabaseContext;
using System.Security.Claims;
using UserService.DTOs;

namespace UserService.JwtServcieContracts
{
    public interface IJwtService
    {
        Task<AuthenticationResponse> CreateJwtToken(ApplicationUser user);
        ClaimsPrincipal? GetPrincipalFromJwtToken(string? token);
    }
}
