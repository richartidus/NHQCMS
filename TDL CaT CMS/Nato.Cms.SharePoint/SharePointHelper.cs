using Microsoft.SharePoint.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.SharePoint
{
    /// <summary>
    /// Helpers methods for interacting with a SharePoint site
    /// </summary>
    static public class SharePointHelper
    {
        /// <summary>
        /// The URL of the SharePoint site this application is installed to
        /// </summary>
        private const string SHAREPOINT_URL = "http://192.168.3.21/";
        
        /// <summary>
        /// Username to use for FormsAuthentication on the ClientContext
        /// </summary>
        private const string USERNAME = "admin";

        /// <summary>
        /// Password to use for FormsAuthentication on the ClientContext
        /// </summary>
        private const string PASSWORD = "B0rw3ll!";

        /// <summary>
        /// Gets a ClientContext to execute queries on SharePoint
        /// </summary>
        /// <returns>ClientContext for the SharePoint site</returns>
        static public ClientContext GetContext()
        {
            var context = new ClientContext(SHAREPOINT_URL);

            //Log on using FormsAuthentication instead of using Windows Identity
            context.AuthenticationMode = ClientAuthenticationMode.FormsAuthentication;
            context.FormsAuthenticationLoginInfo = new FormsAuthenticationLoginInfo(USERNAME, PASSWORD);

            return context;
        }

        /// <summary>
        /// Create a new SharePoint subsite under the applications main SharePoint site
        /// </summary>
        /// <param name="title"></param>
        static public void AddSite(string title)
        {
            var context = GetContext();

            var groupSiteInfo = new WebCreationInformation() { Title = title, Url = title.Replace(' ', '_') };
            var groupSite = context.Web.Webs.Add(groupSiteInfo);

            context.ExecuteQuery();
        }

        /// <summary>
        /// Gets the URL of a SharePoint site based on the sites title
        /// </summary>
        /// <param name="title">The title of the SharePoint site</param>
        /// <returns>Full URL to the SharePoint site, including the host name</returns>
        static public string GetSiteUrl(string title)
        {
            var site = SHAREPOINT_URL + title.Replace(' ', '_');

            return site;
        }
    }
}
