using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Authorize attribute to require that no authorised user can access the resource.
    /// Should be used in conjunction with the [AllowAnonymous] attribute.
    /// </summary>
    public class RequireNotAuthenticatedAttribute : BaseAuthorizeAttribute
    {
        /// <summary>
        /// Adds not authenticated to the standard MVC authorization method.
        /// </summary>
        /// <param name="filterContext">The context the authorization is running in.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.User.Identity.IsAuthenticated == true)
            {
                var errorAlert = new ErrorAlertView
                {
                    Title = "Requires Logout",
                    Message = "This page cannot be accessed while logged in.",
                    Description = "Try logging out before accessing this page."
                };

                filterContext.Result = errorAlert.ErrorViewResult;
            }
        }
    }
}
