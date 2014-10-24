using Microsoft.SharePoint.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.App.Web;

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
        private const string SHAREPOINT_URL = "https://SPSRV-BN:83/";

        /// <summary>
        /// Used by the context to set up sites
        /// </summary>
        private const string NON_SSL_SHAREPOINT_URL = "http://sharepoint/";
        
        /// <summary>
        /// Username to use for FormsAuthentication on the ClientContext
        /// </summary>
        private const string USERNAME = "cms-support@borwell.com";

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
        /// Renames a SharePoint site title and URL based on an existing title
        /// </summary>
        /// <param name="oldTitle">The title of the existing SharePoint site</param>
        /// <param name="newTitle">The new title for the existing SharePoint site</param>
        static public void RenameSite(string oldTitle, string newTitle)
        {
            var context = GetContext();

            var webs = context.Web.Webs;
            context.Load(webs);
            context.ExecuteQuery();

            var existingWeb = webs.Where(w => w.Title == oldTitle).First();
            existingWeb.Title = newTitle;
            existingWeb.ServerRelativeUrl = newTitle.Replace(' ', '_').Replace('&', '_').Replace('/', '_');
            existingWeb.Update();

            context.ExecuteQuery();
        }

        /// <summary>
        /// Create a new SharePoint subsite under the applications main SharePoint site
        /// </summary>
        /// <param name="title"></param>
        static public void AddSite(string title)
        {
            var context = GetContext();

            var groupSiteInfo = new WebCreationInformation() { Title = title, Url = title.Replace(' ', '_').Replace('&', '_').Replace('/', '_') };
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
            var site = SHAREPOINT_URL + title.Replace(' ', '_').Replace('&', '_').Replace('/', '_');

            return site;
        }
    }
}
