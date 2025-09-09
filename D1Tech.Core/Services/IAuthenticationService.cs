using D1Tech.Dentur.Shared.DTOs;
using D1Tech.Core.DTOs;
using Microsoft.AspNetCore.Http;

namespace D1Tech.Core.Services
{
    public interface IAuthenticationService
    {
        // Existing async methods
        Task<Response<TokenDto>> CreateTokenAsync(LoginDto loginDto);
        Task<Response<TokenDto>> CreateTokenByRefreshTokenAsync(string refreshToken);
        Task<Response<NoDataDto>> RevokeRefreshTokenAsync(string refreshToken);
        Task<bool> ValidateTokenAsync(string token);
        Task<bool> ValidateSessionAsync(HttpContext httpContext);

        // Newly converted async methods
        Task<string> DecodeRolesFromTokenAsync(string token);
        Task<string> GetClientIpAddressAsync(HttpContext httpContext);
        Task<string> GetTokenFromCookieAsync(HttpContext httpContext);
        Task<string> GetRefreshTokenFromCookieAsync(HttpContext httpContext);
        Task SetTokenCookiesAsync(TokenDto tokenDto, HttpResponse response);
        Task RemoveTokenCookiesAsync(HttpResponse response);

        // This method remains synchronous as it doesn't involve I/O operations
        Response<ClientTokenDto> CreateTokenByClient(ClientLoginDto clientLoginDto);
    }

}
