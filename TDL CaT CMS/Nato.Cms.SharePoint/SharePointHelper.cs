using System.Net;
using System.Web;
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
