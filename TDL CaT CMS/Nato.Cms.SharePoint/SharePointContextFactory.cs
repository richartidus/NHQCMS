using Microsoft.SharePoint.Client;
using Nato.Cms.Logging;
using System;
using System.Collections;
using System.Linq;
using System.Net;
using System.Web.Configuration;

namespace Nato.Cms.SharePoint
{
    /// <summary>
    /// Helpers methods for interacting with a SharePoint site.
    /// </summary>
    public class SharePointContextFactory : IDisposable
    {
        /// <summary>
        /// Name of the Cookie containing the SharePoint authentication token.
        /// </summary>
        private const string AUTH_COOKIE_NAME = "FedAuth";

        /// <summary>
        /// The URL of the SharePoint site this application is installed to. Must include trailing slash.
        /// </summary>
        private static readonly string SHAREPOINT_URL = WebConfigurationManager.AppSettings["SharePointUrl"];

        /// <summary>
        /// The logger to write messages to.
        /// </summary>
        private readonly ILogger m_logger;

        /// <summary>
        /// The auth cookie to use when communicating with SharePoint.
        /// </summary>
        private Cookie m_authCookie;

        /// <summary>
        /// SharePoint context to run SharePoint queries as.
        /// </summary>
        private ClientContext m_context;

        /// <summary>
        /// Gets a SharePointContextFactory using an auth cookie.
        /// </summary>
        /// <param name="authCookie">The FedAuth cookie to use for the SharePoint Client Context.</param>
        /// <param name="logger">The logger to use for writing debug messages to.</param>
        public SharePointContextFactory(Cookie authCookie, ILogger logger)
        {
            m_logger = logger;

            CheckAuthCookie(authCookie);
            m_authCookie = authCookie;

            CreateContextUsingCookie();
        }

        /// <summary>
        /// Gets a SharePointContextFactory using a user name and password.
        /// </summary>
        /// <param name="userName">The user name to log in to SharePoint with.</param>
        /// <param name="password">The password to log in to SharePoint with.</param>
        /// <param name="logger">The logger to use for writing debug messages to.</param>
        public SharePointContextFactory(string userName, string password, ILogger logger)
        {
            m_logger = logger;

            CreateContextUsingCredentials(userName, password);
        }

        public ClientContext GetSharePointContext()
        {
            return m_context;
        }

        /// <summary>
        /// Checks the state of the passed auth cookie and writes the results to the logger.
        /// </summary>
        /// <param name="authCookie">The cookie to validate.</param>
        private void CheckAuthCookie(Cookie authCookie)
        {
            if (authCookie == null)
            {
                m_logger.Debug("SharePoint helper with Null cookie.");
            }
            else if (authCookie.Value == null)
            {
                m_logger.Debug("SharePoint helper with Null cookie value.");
            }
            else
            {
                m_logger.Debug(string.Format("Creating SharePoint helper with auth cookie: {0}", authCookie.Value));
            }
        }

        /// <summary>
        /// Gets a ClientContext to execute queries on SharePoint.
        /// </summary>
        private void CreateContextUsingCookie()
        {
            m_logger.Trace("Entering SharePointHelper GetContext");

            m_context = new ClientContext(SHAREPOINT_URL);

            // Add the cookie to web requests made by the ClientContext
            m_context.AuthenticationMode = ClientAuthenticationMode.Anonymous;
            m_context.ExecutingWebRequest += (s, e) =>
            {
                m_logger.Debug(
                    string.Format("Executing context request using cookie {0}", m_authCookie?.Value ?? "Null cookie"));

                e.WebRequestExecutor.WebRequest.CookieContainer = new CookieContainer();

                if (m_authCookie != null)
                {
                    e.WebRequestExecutor.WebRequest.CookieContainer.Add(m_authCookie);
                }

                m_logger.Trace("Finished adding cookie to context request.");
            };

            m_logger.Trace("Leaving SharePointHelper GetContext");
        }

        /// <summary>
        /// Creates a client context using a SharePoint user name and password.
        /// </summary>
        /// <param name="userName">The user name to log in to SharePoint with.</param>
        /// <param name="password">The password to log in to SharePoint with.</param>
        private void CreateContextUsingCredentials(string userName, string password)
        {
            m_context = new ClientContext(SHAREPOINT_URL);

            m_context.AuthenticationMode = ClientAuthenticationMode.FormsAuthentication;
            m_context.FormsAuthenticationLoginInfo = new FormsAuthenticationLoginInfo(userName, password);
        }

        /// <summary>
        /// Gets the FedAuth cookie for the SharePoint context in this factory.
        /// </summary>
        /// <returns>Auth cookie.</returns>
        public Cookie GetAuthCookie()
        {
            if (m_authCookie == null)
            {
                m_authCookie = GetCookieFromContext();
            }

            return m_authCookie;
        }

        /// <summary>
        /// Gets the FedAuth cookie for the SharePoint context in this factory by sending a query to the SP server.
        /// </summary>
        /// <returns>Auth cookie.</returns>
        private Cookie GetCookieFromContext()
        {
            var webRequestEventArgs = default(WebRequestEventArgs);
            EventHandler<WebRequestEventArgs> webRequestEventHandler =
                (object sender, WebRequestEventArgs eventArgs) => { webRequestEventArgs = eventArgs; };

            m_context.ExecutingWebRequest += webRequestEventHandler;
            m_context.ExecuteQuery();

            var cookieCollection =
                webRequestEventArgs.WebRequestExecutor.WebRequest.CookieContainer.GetCookies(new Uri(SHAREPOINT_URL));
            var cookie = FindAuthCookie(cookieCollection);

            m_context.ExecutingWebRequest -= webRequestEventHandler;
            return cookie;
        }

        /// <summary>
        /// Finds the SharePoint auth cookie within a CookieCollection.
        /// </summary>
        /// <param name="cookies">CookieCollection to search.</param>
        /// <returns>Auth cookie.</returns>
        private static Cookie FindAuthCookie(IEnumerable cookies)
        {
            return cookies.Cast<Cookie>().First(cookie => cookie.Name == AUTH_COOKIE_NAME);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                m_context?.Dispose();
            }
        }

    }
}
