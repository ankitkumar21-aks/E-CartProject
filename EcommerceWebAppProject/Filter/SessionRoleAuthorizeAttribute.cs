using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EcommerceWebAppProject.Filters
{
    public class SessionRoleAuthorizeAttribute
        : ActionFilterAttribute
    {
        private readonly string[] _allowedRoles;

        public SessionRoleAuthorizeAttribute(
            params string[] roles)
        {
            _allowedRoles = roles;
        }

        public override void OnActionExecuting(
            ActionExecutingContext context)
        {
            var httpContext =
                context.HttpContext;

            var userId =
                httpContext.Session
                    .GetInt32("UserId");

            if (userId == null)
            {
                context.Result =
                    new RedirectToActionResult(
                        "Login",
                        "Account",
                        null);

                return;
            }

            var role =
                httpContext.Session
                    .GetString("RoleName");

            if (string.IsNullOrEmpty(role) ||
                !_allowedRoles.Contains(role))
            {
                context.Result =
                    new RedirectToActionResult(
                        "AccessDenied",
                        "Account",
                        null);
            }
        }
    }
}