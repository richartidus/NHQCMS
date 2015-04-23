using System.Net;
using System.Web.Mvc;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Extensions for MVC controllers.
    /// </summary>
    public static class ControllerExtensions
    {
        /// <summary>
        /// Gets the users SharePoint cookie from their session.
        /// </summary>
        /// <param name="controller">The controller containing the session of the user.</param>
        /// <returns>SharePoint auth cookie to use in requests to SharePoint.</returns>
        public static Cookie GetSharePointCookie(this Controller controller)
        {
            return (Cookie) controller.Session[SharePointHelper.COOKIE_SESSION_VARIABLE];
        }
    }
}