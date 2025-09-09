using D1Tech.Dentur.Shared.Constants;
using D1Tech.Dentur.Shared.Extensions;
using Microsoft.AspNetCore.Http;
using Org.BouncyCastle.Asn1.Mozilla;
using System.Security.Claims;

namespace D1Tech.Dentur.Shared.Services
{
    public class SharedIdentityService : ISharedIdentityService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SharedIdentityService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetUserId => _httpContextAccessor?.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        public string GetUserName => _httpContextAccessor?.HttpContext?.User.FindFirst(ClaimTypes.Name)?.Value;

        public string GetUserFirstName => _httpContextAccessor?.HttpContext?.User.FindFirst("firstname")?.Value;

        public string GetUserLastName => _httpContextAccessor?.HttpContext?.User.FindFirst("lastname")?.Value;

        public string GetEmail => _httpContextAccessor?.HttpContext?.User.FindFirst(ClaimTypes.Email)?.Value;

        public string[] GetRoles => _httpContextAccessor?.HttpContext?.User.FindAll(ClaimTypes.Role)?.Select(x => x.Value).ToArray();
        public string[] GetAbilities => _httpContextAccessor?.HttpContext?.User.FindAll("ability")?.Select(x => x.Value).ToArray();

        public bool IsSuperAdmin => GetRoles.Contains(Roles.SUPER_ADMIN.ToName());
        public bool IsAdmin => GetRoles.Contains(Roles.ADMIN.ToName());
        public bool IsManager => GetRoles.Contains(Roles.MANAGER.ToName());
        public bool IsAccounter => GetRoles.Contains(Roles.ACCOUNTER.ToName());
        public bool IsCashier => GetRoles.Contains(Roles.CASHIER.ToName());

    }
}
