using Nato.Cms.App.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Attribute to make sure a logged in user cannot access the page (for use on login/signup pages).
    /// Should be used in conjunction with the [AllowAnonymous] attribute.
    /// </summary>
    public class RequireAnonymousAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.User.Identity.IsAuthenticated == true)
            {
                var errorAlert = new ErrorAlertView {
                    Title = "Requires Logout",
                    Message = "This page cannot be accessed while logged in.",
                    Description = "Try logging out before accessing this page."
                };

                filterContext.Result = errorAlert.ErrorViewResult;
            }
        }
    }
}