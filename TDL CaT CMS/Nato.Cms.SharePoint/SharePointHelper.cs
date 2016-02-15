using System.Web;
using System.Web.Configuration;

namespace Nato.Cms.SharePoint
{
    /// <summary>
    /// Helpers methods for interacting with a SharePoint site.
    /// </summary>
    public static class SharePointHelper
    {
        /// <summary>
        /// The URL of the SharePoint site this application is installed to. Must include trailing slash.
        /// </summary>
        public static readonly string SHAREPOINT_URL = WebConfigurationManager.AppSettings["SharePointUrl"];

        /// <summary>
        /// The key name used in the Session variable to store the auth cookie.
        /// </summary>
        public const string COOKIE_SESSION_VARIABLE = "SPAuthCookie";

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
