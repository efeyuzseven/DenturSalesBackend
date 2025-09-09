using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace D1Tech.Dentur.API.Attributes
{
    public class HasAbilityAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string _abilityName;

        public HasAbilityAttribute(string abilityName)
        {
            _abilityName = abilityName;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;

            if (!user.Identity.IsAuthenticated)
            {
                context.Result = new ForbidResult();
                return;
            }
            var isAtLeastAdmin = user.IsInRole("Admin") || user.IsInRole("SuperAdmin");

            var hasAbility = user.Claims
                .Any(c => c.Type == "ability" && c.Value == _abilityName);

            if (!isAtLeastAdmin && !hasAbility)
            {
                context.Result = new ForbidResult();
                return;
            }
        }
    }

}
