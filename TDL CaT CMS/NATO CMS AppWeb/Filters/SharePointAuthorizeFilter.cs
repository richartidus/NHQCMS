using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Common.Logging;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Extends the default authorize attribute to also check for a SharePoint auth cookie.
    /// </summary>
    public class SharePointAuthorizeFilter : AuthorizeAttribute
    {
        /// <summary>
        /// Logger to log messages to.
        /// </summary>
        private ILogger m_logger;

        /// <summary>
        /// Creates a new SharePointAuthorizeFilter using the passed logger.
        /// </summary>
        /// <param name="logger">Logger to log debug things to.</param>
        public SharePointAuthorizeFilter(ILogger logger)
        {
            m_logger = logger;
        }

        /// <summary>
        /// Authorize the user using the default AuthorizeAttribute OnAuthorization()
        /// and a check for the SharePoint cookie. Needs to be called via an OnAuthorization call
        /// with one parameter since that is what MVC will be using.
        /// </summary>
        /// <param name="filterContext">The context the authorization is running within.</param>
        /// <param name="formsAuthenticationService">The FormsAuthenticationService to use when working with FormsAuthentication.</param>
        public void OnAuthorization(
            AuthorizationContext filterContext, 
            IFormsAuthenticationService formsAuthenticationService)
        {
            m_logger.Trace("Entering OnAuthorization.");

            m_logger.Trace("Calling AuthorizeAttribute base OnAuthorization.");
            base.OnAuthorization(filterContext);
            m_logger.Trace("AuthorizeAttribute base OnAuthorization done.");

            if (UserIsAuthenticated(filterContext) && !UserHasSharePointCookie(filterContext))
            {
                m_logger.Debug("User is authenticated but user does not have SharePoint cookie. Logging user out.");
                formsAuthenticationService.SignOut();
                formsAuthenticationService.RedirectToLoginPage();
                m_logger.Trace("User signed out. Redirecting to Login page.");
            }

            m_logger.Trace("Leaving OnAuthorization.");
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
        /// <param name="filterContext">The context to check the user is logged in on.</param>
        /// <returns>True if the user is logged in, false otherwise.</returns>
        private bool UserIsAuthenticated(AuthorizationContext filterContext)
        {
            var userIsAuthenticated = filterContext.HttpContext.User.Identity.IsAuthenticated;

            if (userIsAuthenticated)
            {
                var currentUserName = filterContext.RequestContext.HttpContext.User.Identity.Name ?? "Null Username";
                m_logger.Debug(string.Format("User is authenticated as {0}.", currentUserName));
            }
            else
            {
                m_logger.Debug("User is not authenticated.");
            }

            return userIsAuthenticated;
        }

        /// <summary>
        /// Checks to see if the user has a SharePoint Auth Cookie set in the session.
        /// </summary>
        /// <param name="filterContext">The context to look for the cookie in.</param>
        /// <returns>True if the user has the cookie, false otherwise.</returns>
        private bool UserHasSharePointCookie(AuthorizationContext filterContext)
        {
            var userHasSharePointCookie = filterContext.HttpContext.Session[SharePointHelper.COOKIE_SESSION_VARIABLE] !=
                                          null;

            if (userHasSharePointCookie)
            {
                m_logger.Debug("User has SharePoint cookie.");
            }
            else
            {
                m_logger.Debug("User does not have SharePoint cookie.");
            }

            return userHasSharePointCookie;
        }
    }
}
