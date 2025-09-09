using D1Tech.Dentur.Shared.Services;
using D1Tech.Core.DTOs;
using D1Tech.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using D1Tech.Dentur.Shared.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using D1Tech.Core.Entities.Concretes;

namespace D1Tech.Dentur.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController : BaseController
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly ILogger<AuthController> _logger;
        private readonly ISharedIdentityService _sharedIdentityService;
        private readonly IUserService _userService;
        private readonly UserManager<UserApp> _userManager;

        public AuthController(
            IAuthenticationService authenticationService,
            ISharedIdentityService sharedIdentityService,
            ILogger<AuthController> logger,
            IUserService userService,
            UserManager<UserApp> userManager
        )
        {
            _authenticationService = authenticationService;
            _sharedIdentityService = sharedIdentityService;
            _logger = logger;
            _userService = userService;
            _userManager = userManager;
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Giriş yap ve token oluştur")]
        [SwaggerResponse(200, "Token başarıyla oluşturuldu", typeof(TokenDto))]
        [SwaggerResponse(400, "Giriş bilgileri hatalı")]
        public async Task<IActionResult> CreateToken(LoginDto loginDto)
        {
            var clientIp = await _authenticationService.GetClientIpAddressAsync(HttpContext);
            _logger.LogInformation("Login attempt from IP: {ClientIp}", clientIp);

            var result = await _authenticationService.CreateTokenAsync(loginDto);
            if (!result.IsSuccess)
            {
                _logger.LogWarning("Login failed for user {Email}", loginDto.Email);
                return BadRequest(result.Error);
            }

            await _authenticationService.SetTokenCookiesAsync(result.Data, Response);
            _logger.LogInformation("Login successful for user {Email}", loginDto.Email);
            return Ok(result.Data);
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Refresh token ile yeni token oluştur", Description = "Mevcut refresh token kullanılarak yeni bir JWT token oluşturur")]
        [SwaggerResponse(200, "Token başarıyla oluşturuldu", typeof(TokenDto))]
        [SwaggerResponse(400, "Refresh token geçersiz")]
        [SwaggerResponse(404, "Refresh token veya kullanıcı bulunamadı")]
        [SwaggerResponse(500, "Sunucu hatası")]
        public async Task<IActionResult> CreateTokenByRefreshToken(RefreshTokenDto refreshTokenDto)
        {
            _logger.LogInformation("Token yenileme talebinde bulunuldu - Token: {Token}", refreshTokenDto.Token);

            var result = await _authenticationService.CreateTokenByRefreshTokenAsync(refreshTokenDto.Token);

            if (result.IsSuccess)
            {
                await _authenticationService.SetTokenCookiesAsync(result.Data, Response);
                _logger.LogInformation("Token yenileme başarılı");
            }
            else
            {
                _logger.LogWarning("Token yenileme başarısız: {Error}", result.Error);
            }

            return ActionResultInstance(result);
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Refresh token ile token yenile")]
        [SwaggerResponse(200, "Token başarıyla yenilendi", typeof(TokenDto))]
        [SwaggerResponse(400, "Refresh token eksik veya geçersiz")]
        public async Task<IActionResult> RefreshToken()
        {
            var refreshToken = await _authenticationService.GetRefreshTokenFromCookieAsync(HttpContext);
            if (string.IsNullOrEmpty(refreshToken))
            {
                return BadRequest(new { error = "Refresh token is missing" });
            }

            var result = await _authenticationService.CreateTokenByRefreshTokenAsync(refreshToken);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Error);
            }

            await _authenticationService.SetTokenCookiesAsync(result.Data, Response);
            return Ok(result.Data);
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Kullanıcı oturumunu kontrol et", Description = "Kullanıcının oturumunun geçerli olup olmadığını kontrol eder")]
        [SwaggerResponse(200, "Oturum geçerli")]
        [SwaggerResponse(401, "Oturum geçersiz veya token eksik")]
        public async Task<IActionResult> CheckSession()
        {
            var isValid = await _authenticationService.ValidateSessionAsync(HttpContext);
            if (!isValid) return Unauthorized();
            
            // Oturum geçerliyse, mevcut token ile kullanıcı bilgilerini al
            var token = await _authenticationService.GetTokenFromCookieAsync(HttpContext);
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadToken(token) as JwtSecurityToken;
            
            var userId = jwtToken.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return Unauthorized();
            
            // Kullanıcı rollerini alıp cookie'leri güncelle
            var roles = await _userManager.GetRolesAsync(user);
            
            var rolesCookieOptions = new CookieOptions
            {
                HttpOnly = false,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Path = "/",
                Expires = jwtToken.ValidTo
            };
            
            Response.Cookies.Append("userRoles", string.Join(",", roles), rolesCookieOptions);
            
            return Ok();
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Refresh token iptal et")]
        [SwaggerResponse(200, "Refresh token başarıyla iptal edildi")]
        [SwaggerResponse(400, "Refresh token eksik")]
        public async Task<IActionResult> RevokeRefreshToken()
        {
            var refreshToken = await _authenticationService.GetRefreshTokenFromCookieAsync(HttpContext);
            if (string.IsNullOrEmpty(refreshToken))
            {
                return BadRequest(new { error = "Refresh token is missing" });
            }

            var result = await _authenticationService.RevokeRefreshTokenAsync(refreshToken);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Error);
            }

            await _authenticationService.RemoveTokenCookiesAsync(Response);
            return Ok();
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Client ile token oluştur", Description = "Client bilgileri ile yeni bir JWT token oluşturur")]
        [SwaggerResponse(200, "Token başarıyla oluşturuldu", typeof(TokenDto))]
        [SwaggerResponse(400, "Client giriş bilgileri hatalı")]
        public IActionResult CreateTokenByClient(ClientLoginDto clienLoginDto)
        {
            var result = _authenticationService.CreateTokenByClient(clienLoginDto);
            return ActionResultInstance(result);
        }

        [HttpGet]
        [Authorize]
        [SwaggerOperation(Summary = "Kullanıcı yeteneklerini getir", Description = "Kullanıcının sahip olduğu yetenekleri listeler")]
        [SwaggerResponse(200, "Yetenekler başarıyla getirildi", typeof(Response<IEnumerable<string>>))]
        [SwaggerResponse(401, "Yetkilendirme hatası")]
        [SwaggerResponse(404, "Kullanıcı bulunamadı")]
        public async Task<IActionResult> GetUserAbilities()
        {
            var userId = _sharedIdentityService.GetUserId;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await _userService.GetUserAbilitiesAsync(userId);
            return ActionResultInstance(result);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<IActionResult> GetAllRoles()
        {
            try
            {
                // Use UserService to get roles instead of RoleManager
                var result = await _userService.GetAllRolesAsync();
                return ActionResultInstance(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving roles");
                return StatusCode(500, Response<NoDataDto>.Fail("An error occurred while retrieving roles", 500, true));
            }
        }
    }
}