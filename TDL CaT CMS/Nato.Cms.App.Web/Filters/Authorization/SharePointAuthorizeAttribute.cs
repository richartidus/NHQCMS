using System.Web.Mvc;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Extends the default authorize attribute to also check for a SharePoint Auth cookie.
    /// </summary>
    public class SharePointAuthorizeAttribute : BaseAuthorizeAttribute
    {
        /// <summary>
        /// Logger for logging information.
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="SharePointAuthorizeAttribute"/> class.
        /// </summary>
        /// <param name="logger">Logger to write messages to.</param>
        public SharePointAuthorizeAttribute(ILogger logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Authorize the user using the default AuthorizeAttribute OnAuthorization()
        /// and a check for the SharePoint cookie. Needs to be called via an OnAuthorization call
        /// with one parameter since that is what MVC will be using.
        /// </summary>
        /// <param name="filterContext">The context the authorization is running within.</param>
        /// <param name="formsAuthenticationService">The FormsAuthenticationService to use when working with FormsAuthentication.</param>
        public void OnAuthorization(AuthorizationContext filterContext, IFormsAuthenticationService formsAuthenticationService)
        {
            _logger.Trace("Entering OnAuthorization.");

            _logger.Trace("Calling AuthorizeAttribute base OnAuthorization.");
            base.OnAuthorization(filterContext);
            _logger.Trace("AuthorizeAttribute base OnAuthorization done.");

            if (UserIsAuthenticated(filterContext) && UserHasSharePointCookie(filterContext) == false)
            {
                _logger.Debug("User is authenticated but user does not have SharePoint cookie. Logging user out.");
                formsAuthenticationService.SignOut();
                //formsAuthenticationService.RedirectToLoginPage();
                _logger.Trace("User signed out. Redirecting to Login page.");
            }

            _logger.Trace("Leaving OnAuthorization.");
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
                _logger.Debug(string.Format("User is authenticated as {0}.", currentUserName));
            }
            else
            {
                _logger.Debug("User is not authenticated.");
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
            var userHasSharePointCookie = filterContext.HttpContext.Session[SharePointHelper.COOKIE_SESSION_VARIABLE] != null;

            if (userHasSharePointCookie)
            {
                _logger.Debug("User has SharePoint cookie.");
            }
            else
            {
                _logger.Debug("User does not have SharePoint cookie.");
            }

            return userHasSharePointCookie;
        }
    }
}
