using Nato.Cms.App.Web.Services;
using Nato.Cms.SharePoint;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Extends the default authroize attribute to also check for a SharePoint auth cookie.
    /// </summary>
    public class SharePointAuthorizeFilter : AuthorizeAttribute
    {
        /// <summary>
        /// Authorize the user using the default AuthorizeAttribute OnAuthorization()
        /// and a check for the SharePoint cookie. Needs to be called via an OnAuthorization call
        /// with one parameter since that is what MVC will be using.
        /// </summary>
        /// <param name="filterContext">The context the authorization is running within.</param>
        /// <param name="formsAuthenticationService">The FormsAuthenticationService to use when working with FormsAuthentication.</param>
        public void OnAuthorization(AuthorizationContext filterContext, IFormsAuthenticationService formsAuthenticationService)
        {
            base.OnAuthorization(filterContext);

            if (UserIsAuthenticated(filterContext) && !UserHasSharePointCookie(filterContext))
            {
                formsAuthenticationService.SignOut();
                formsAuthenticationService.RedirectToLoginPage();
            }
        }

        /// <summary>
        /// Called by MVC when loading a page. Calls the main OnAuthorization method above using a new FormsAuthenticationService.
        /// This is so the main OnAuthorization method can be called with a mocked FormsAuthenticationService when testing.
        /// </summary>
        /// <param name="filterContext">The context this authorization is running on.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            OnAuthorization(filterContext, new FormsAuthenticationService());
        }

        /// <summary>
        /// Checks to see if the current user is authenticated in the HttpContext.
        /// </summary>
        /// <param name="filterContext">The context to check the user is logged in in.</param>
        /// <returns>True if the user is logged in, false otherwise.</returns>
        private bool UserIsAuthenticated(AuthorizationContext filterContext)
        {
            return filterContext.HttpContext.User.Identity.IsAuthenticated;
        }

        /// <summary>
        /// Checks to see if the user has a SharePoint Auth Cookie set in the session.
        /// </summary>
        /// <param name="filterContext">The context to look for the cookie in.</param>
        /// <returns>True if the user has the cookie, false otherwise.</returns>
        private bool UserHasSharePointCookie(AuthorizationContext filterContext){
            return filterContext.HttpContext.Session[SharePointHelper.COOKIE_SESSION_VARIABLE] != null;
        }
    }
}