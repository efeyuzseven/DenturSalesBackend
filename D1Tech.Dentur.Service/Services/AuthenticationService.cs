using D1Tech.Dentur.Shared.DTOs;
using D1Tech.Core.Configurations;
using D1Tech.Core.DTOs;
using D1Tech.Core.Entities.Concretes;
using D1Tech.Core.Repositories;
using D1Tech.Core.Services;
using D1Tech.Core.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace D1Tech.Dentur.Service.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly List<Client> _clients;
        private readonly ITokenService _tokenService;
        private readonly UserManager<UserApp> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<UserRefreshToken, string> _userRefreshTokenService;
        private readonly ILogger<AuthenticationService> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IConfiguration _configuration;

        public AuthenticationService(IOptions<List<Client>> optionsClient, ITokenService tokenService, UserManager<UserApp> userManager, IUnitOfWork unitOfWork, IGenericRepository<UserRefreshToken, string> userRefreshTokenService, ILogger<AuthenticationService> logger, IHttpContextAccessor contextAccessor, IConfiguration configuration)
        {
            _clients = optionsClient.Value;
            _tokenService = tokenService;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _userRefreshTokenService = userRefreshTokenService;
            _logger = logger;
            _contextAccessor = contextAccessor;
            _configuration = configuration;
            _userManager = userManager;
        }

        public async Task<Response<TokenDto>> CreateTokenAsync(LoginDto loginDto)
        {
            if (loginDto == null) throw new ArgumentNullException(nameof(loginDto));

            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null) return Response<TokenDto>.Fail("Email or Password is wrong", 400, true);

            if (!await _userManager.CheckPasswordAsync(user, loginDto.Password))
                return Response<TokenDto>.Fail("Email or Password is wrong", 400, true);

            var token = await _tokenService.CreateToken(user);

            var userRefreshToken = await _userRefreshTokenService
                .Where(x => x.UserId == user.Id)
                .SingleOrDefaultAsync();

            if (userRefreshToken == null)
            {
                userRefreshToken = new UserRefreshToken
                {
                    UserId = user.Id,
                    Code = token.RefreshToken,
                    Expiration = token.RefreshTokenExpiration
                };
                await _userRefreshTokenService.AddAsync(userRefreshToken);
            }
            else
            {
                userRefreshToken.Code = token.RefreshToken;
                userRefreshToken.Expiration = token.RefreshTokenExpiration;
                _userRefreshTokenService.Update(userRefreshToken);
            }

            await _unitOfWork.CommitAsync();
            //await SetTokenCookiesAsync(token, user); causes duplicate set-cookie

            return Response<TokenDto>.Success(token, 200);
        }

        public async Task<Response<TokenDto>> CreateTokenByRefreshTokenAsync(string refreshToken)
        {
            try
            {
                if (string.IsNullOrEmpty(refreshToken))
                {
                    _logger.LogWarning("Refresh token is empty or null");
                    return Response<TokenDto>.Fail("Invalid refresh token", 400, true);
                }

                var existRefreshToken = await _userRefreshTokenService
                    .Where(x => x.Code == refreshToken)
                    .SingleOrDefaultAsync();

                if (existRefreshToken == null)
                {
                    _logger.LogWarning("Refresh token not found: {RefreshToken}", refreshToken);
                    return Response<TokenDto>.Fail("Refresh token not found", 404, true);
                }

                if (existRefreshToken.Expiration < DateTime.UtcNow)
                {
                    _logger.LogWarning("Refresh token expired for token: {RefreshToken}", refreshToken);
                    return Response<TokenDto>.Fail("Refresh token has expired", 400, true);
                }

                var user = await _userManager.FindByIdAsync(existRefreshToken.UserId);
                if (user == null)
                {
                    _logger.LogWarning("User not found for refresh token: {RefreshToken}", refreshToken);
                    return Response<TokenDto>.Fail("User not found", 404, true);
                }

                if (!user.EmailConfirmed)
                {
                    _logger.LogWarning("User email not confirmed for user: {UserId}", user.Id);
                    return Response<TokenDto>.Fail("User email not confirmed", 400, true);
                }

                var tokenDto = await _tokenService.CreateToken(user);

                // Refresh token rotasyonu
                existRefreshToken.Code = tokenDto.RefreshToken;
                existRefreshToken.Expiration = tokenDto.RefreshTokenExpiration;
                _userRefreshTokenService.Update(existRefreshToken);

                try
                {
                    await _unitOfWork.CommitAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Database error while updating refresh token for user: {UserId}", user.Id);
                    return Response<TokenDto>.Fail("Failed to update refresh token", 500, true);
                }

                _logger.LogInformation("Successfully created new token for user: {UserId}", user.Id);

                return Response<TokenDto>.Success(tokenDto, 200);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in CreateTokenByRefreshTokenAsync for token: {RefreshToken}", refreshToken);
                return Response<TokenDto>.Fail("An unexpected error occurred", 500, true);
            }
        }
        public Response<ClientTokenDto> CreateTokenByClient(ClientLoginDto clientLoginDto)
        {
            var client = _clients.SingleOrDefault(x => x.Id == clientLoginDto.ClientId && x.Secret == clientLoginDto.ClientSecret);

            if (client == null)
            {
                return Response<ClientTokenDto>.Fail("ClientId or ClientSecret not found", 404, true);
            }

            var token = _tokenService.CreateTokenByClient(client);

            return Response<ClientTokenDto>.Success(token, 200);
        }



        public async Task<Response<NoDataDto>> RevokeRefreshTokenAsync(string refreshToken)
        {
            var existRefreshToken = await _userRefreshTokenService.Where(x => x.Code == refreshToken).SingleOrDefaultAsync();

            if (existRefreshToken == null)
            {
                return Response<NoDataDto>.Fail("Refresh token not found", 404, true);
            }

            _userRefreshTokenService.Remove(existRefreshToken);
            await _unitOfWork.CommitAsync();

            return Response<NoDataDto>.Success(200);
        }
        public async Task<bool> ValidateTokenAsync(string token)
        {
            if (_tokenService.ValidateToken(token, out var principal))
            {
                var userId = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null || !user.EmailConfirmed)
                {
                    return false;
                }

                return true;
            }

            return false;
        }

        private async Task SetTokenCookiesAsync(TokenDto tokenDto, UserApp userApp)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/",
                Expires = tokenDto.AccessTokenExpiration
            };

            _contextAccessor.HttpContext.Response.Cookies.Append("DenturSalesJwt", tokenDto.AccessToken, cookieOptions);

            cookieOptions.Expires = tokenDto.RefreshTokenExpiration;
            _contextAccessor.HttpContext.Response.Cookies.Append("DenturSalesRefresh", tokenDto.RefreshToken, cookieOptions);

            var userRoles = await _userManager.GetRolesAsync(userApp);
            var rolesCookieOptions = new CookieOptions
            {
                HttpOnly = false,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/",
                Expires = tokenDto.AccessTokenExpiration
            };

            _contextAccessor.HttpContext.Response.Cookies.Append("DenturSalesUserRoles", string.Join(",", userRoles), rolesCookieOptions);
        }

        private void RemoveTokenCookies()
        {
            _contextAccessor.HttpContext.Response.Cookies.Delete("DenturSalesJwt");
            _contextAccessor.HttpContext.Response.Cookies.Delete("DenturSalesRefresh");
            _contextAccessor.HttpContext.Response.Cookies.Delete("DenturSalesUserRoles");
        }



        public async Task SetTokenCookiesAsync(TokenDto tokenDto, HttpResponse response)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/",
                Expires = tokenDto.AccessTokenExpiration
            };

            response.Cookies.Append("DenturSalesJwt", tokenDto.AccessToken, cookieOptions);

            cookieOptions.Expires = tokenDto.RefreshTokenExpiration;
            response.Cookies.Append("DenturSalesRefresh", tokenDto.RefreshToken, cookieOptions);

            var roles = await DecodeRolesFromTokenAsync(tokenDto.AccessToken);
            var rolesCookieOptions = new CookieOptions
            {
                HttpOnly = false,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/",
                Expires = tokenDto.AccessTokenExpiration
            };

            response.Cookies.Append("DenturSalesUserRoles", roles, rolesCookieOptions);
        }


        public Task RemoveTokenCookiesAsync(HttpResponse response)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Path = "/",
            };

            response.Cookies.Delete("DenturSalesJwt", cookieOptions);
            response.Cookies.Delete("DenturSalesRefresh", cookieOptions);
            response.Cookies.Delete("DenturSalesUserRoles", cookieOptions);

            return Task.CompletedTask;
        }

        public async Task<string> DecodeRolesFromTokenAsync(string token)
        {
            return await Task.Run(() =>
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadToken(token) as JwtSecurityToken;

                var roles = jwtToken?.Claims
                    .Where(c => c.Type == "role")
                    .Select(c => c.Value)
                    .ToList();

                return roles != null ? string.Join(",", roles) : string.Empty;
            });
        }

        public Task<string> GetClientIpAddressAsync(HttpContext httpContext)
        {
            if (httpContext.Connection.RemoteIpAddress != null)
            {
                return Task.FromResult(httpContext.Connection.RemoteIpAddress.ToString());
            }
            return Task.FromResult("Bilinmiyor");
        }

        public Task<string> GetTokenFromCookieAsync(HttpContext httpContext)
        {
            return Task.FromResult(httpContext.Request.Cookies["DenturSalesJwt"]);
        }
        public async Task<bool> ValidateSessionAsync(HttpContext httpContext)
        {
            var token = await GetTokenFromCookieAsync(httpContext);

            if (string.IsNullOrEmpty(token))
            {
                return false;
            }

            return await ValidateTokenAsync(token);
        }
        public Task<string> GetRefreshTokenFromCookieAsync(HttpContext httpContext)
        {
            return Task.FromResult(httpContext.Request.Cookies["DenturSalesRefresh"]);
        }
    }

}

