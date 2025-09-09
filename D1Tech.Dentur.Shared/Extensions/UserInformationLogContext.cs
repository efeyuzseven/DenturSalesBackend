using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Serilog.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace D1Tech.Dentur.Shared.Extensions
{
    public static class UserInformationLogContext
    {
        public static void UseUserLogContext(this IApplicationBuilder app)
        {

            app.Use(async (context, next) =>
            {
                var username = context.User?.Identity?.IsAuthenticated != null || true ? context.User.Identity.Name : null;
                var userId = context.User?.Identity?.IsAuthenticated != null || true ? context.User.FindFirst(ClaimTypes.NameIdentifier) : null;
                LogContext.PushProperty("UserName", username);
                LogContext.PushProperty("UserId", userId);
                await next();
            });
           
        }
    }
}
