using System.Net;
using System.Web;
using System.Runtime.Remoting.Contexts;
using Microsoft.SharePoint.Client;
using System;
using System.Linq;
using System.Web.Configuration;
using Nato.Cms.Common.Logging;

namespace Nato.Cms.SharePoint
{
    /// <summary>
    /// Helpers methods for interacting with a SharePoint site.
    /// </summary>
    public class SharePointHelper
    {
        /// <summary>
        /// The URL of the SharePoint site this application is installed to. Must include trailing slash.
        /// </summary>
        public static string SHAREPOINT_URL = WebConfigurationManager.AppSettings["SharePointUrl"];

        /// <summary>
        /// Name of the Cookie containing the SharePoint authentication token.
        /// </summary>
        public const string AUTH_COOKIE_NAME = "FedAuth";

        /// <summary>
        /// The key name used in the Session variable to store the auth cookie.
        /// </summary>
        public const string COOKIE_SESSION_VARIABLE = "SPAuthCookie";

        /// <summary>
        /// The auth cookie to use when communicating with SharePoint.
        /// </summary>
        private readonly Cookie m_AuthCookie;

        /// <summary>
        /// The logger to write messages to.
        /// </summary>
        private readonly ILogger m_logger;

        /// <summary>
        /// Create a new instance of SharePointHelper using the provided authentication cookie.
        /// </summary>
        /// <param name="authCookie">The FedAuth cookie to use for the SharePoint Client Context.</param>
        /// <param name="logger">The logger to use for writing debug messages to.</param>
        public SharePointHelper(Cookie authCookie, ILogger logger)
        {
            m_logger = logger;

            m_logger.Debug(String.Format("Creating SharePoint helper with auth cookie: {0}", authCookie.Value ?? "Null cookie"));
            m_AuthCookie = authCookie;
        }

        /// <summary>
        /// Gets a ClientContext to execute queries on SharePoint.
        /// </summary>
        /// <returns>ClientContext for the SharePoint site.</returns>
        public ClientContext GetContext()
        {
            m_logger.Trace("Entering SharePointHelper GetContext");

            var context = new ClientContext(SHAREPOINT_URL);

            //Add the cookie to web requests made by the ClientContext
            context.AuthenticationMode = ClientAuthenticationMode.Anonymous;
            context.ExecutingWebRequest += (s, e) =>
            {
                m_logger.Debug(String.Format("Executing context request using cookie {0}", m_AuthCookie.Value ?? "Null cookie"));
                
                e.WebRequestExecutor.WebRequest.CookieContainer = new CookieContainer();
                e.WebRequestExecutor.WebRequest.CookieContainer.Add(m_AuthCookie);

                m_logger.Trace("Finished adding cookie to context request.");
            };

            m_logger.Trace("Leaving SharePointHelper GetContext");
            return context;
        }

        /// <summary>
        /// Gets the current users username.
        /// </summary>
        /// <returns>The current SharePoint users username.</returns>
        public string GetUserId()
        {
            var context = GetContext();
            context.Load(context.Web.CurrentUser);
            context.ExecuteQuery();
            return context.Web.CurrentUser.UserId.NameId;
        }

        /// <summary>
        /// Gets the current users email address.
        /// </summary>
        /// <returns>The current SharePoint users email address.</returns>
        public string GetUserEmail()
        {
            var context = GetContext();
            context.Load(context.Web.CurrentUser);
            context.ExecuteQuery();
            return context.Web.CurrentUser.Email.ToLower();
        }

        /// <summary>
        /// Gets the FedAuth cookie for the SharePoint context.
        /// </summary>
        /// <param name="userName">Username to use in the Forms Authentication.</param>
        /// <param name="password">Password to use in the Forms Authentication.</param>
        /// <returns>Auth cookie.</returns>
        static public Cookie GetAuthCookie(string userName, string password, ILogger logger)
        {
            logger.Trace(String.Format("Getting auth cookie for user name: {0}", userName ?? "Null Username"));
            
            var context = new ClientContext(SHAREPOINT_URL);

            WebRequestEventArgs args = null;

            context.ExecutingWebRequest += (s, e) =>
            {
                args = e;
            };
            
            context.AuthenticationMode = ClientAuthenticationMode.FormsAuthentication;
            context.FormsAuthenticationLoginInfo = new FormsAuthenticationLoginInfo(userName, password);

            context.ExecuteQuery();

            var cookieCollection = args.WebRequestExecutor.WebRequest.CookieContainer.GetCookies(new Uri(SHAREPOINT_URL));
            var authCookie = FindAuthCookie(cookieCollection);

            logger.Trace(String.Format("Got auth cookie with value: {0}", authCookie.Value ?? "Null cookie"));
            return authCookie;
        }

        /// <summary>
        /// Finds the SharePoint auth cookie within a CookieCollection.
        /// </summary>
        /// <param name="cookies">CookieCollection to search.</param>
        /// <returns>Auth cookie if found, null otherwise.</returns>
        static public Cookie FindAuthCookie(CookieCollection cookies)
        {
            return cookies.Cast<Cookie>().FirstOrDefault(cookie => cookie.Name == AUTH_COOKIE_NAME);
        }

        /// <summary>
        /// Renames a SharePoint site title and URL based on an existing title.
        /// </summary>
        /// <param name="oldTitle">The title of the existing SharePoint site.</param>
        /// <param name="newTitle">The new title for the existing SharePoint site.</param>
        public void RenameSite(string oldTitle, string newTitle)
        {
            var context = GetContext();

            var webs = context.Web.Webs;
            context.Load(webs);
            context.ExecuteQuery();

            var existingWeb = webs.First(w => w.Title == oldTitle);
            existingWeb.Title = newTitle;
            existingWeb.ServerRelativeUrl = GetUrlOfString(newTitle);
            existingWeb.Update();

            context.ExecuteQuery();
        }

        /// <summary>
        /// Create a new SharePoint subsite under the applications main SharePoint site.
        /// </summary>
        /// <param name="title">The title of the new SharePoint site.</param>
        public void AddSite(string title)
        {
            var context = GetContext();

            var groupSiteInfo = new WebCreationInformation { Title = title, Url = GetUrlOfString(title) };
            context.Web.Webs.Add(groupSiteInfo);

            context.ExecuteQuery();
        }

        /// <summary>
        /// Gets the URL of a SharePoint site based on the sites title.
        /// </summary>
        /// <param name="title">The title of the SharePoint site.</param>
        /// <returns>Full URL to the SharePoint site, including the host name.</returns>
        static public string GetSiteUrl(string title)
        {
            var site = SHAREPOINT_URL + GetUrlOfString(title);

            return site;
        }

        /// <summary>
        /// Gets URL encoded version of passed string. Characters ' ', '&amp;' and '/' are first replaced with '_'.
        /// </summary>
        /// <param name="str">The string to convert.</param>
        /// <returns>URL encoded string.</returns>
        static public string GetUrlOfString(string str)
        {
            var url = HttpUtility.UrlEncode(str.Replace(' ', '_').Replace('&', '_').Replace('/', '_'));

            return url;
        }
    }
}
