using Microsoft.SharePoint.Client;
using System.Linq;
using System.Web.Configuration;
using Nato.Cms.SharePoint.Exceptions;
using Nato.Cms.SharePoint.Extensions;

namespace Nato.Cms.SharePoint
{
    /// <summary>
    /// Static class for performing administrative actions on SharePoint.
    /// Methods within this class use the CMS system account on SharePoint.
    /// </summary>
    public static class SharePointAdmin
    {
        /// <summary>
        /// The username of the SharePoint account to be used for system administrative tasks.
        /// </summary>
        private static string SYSTEM_ACCOUNT_LOGINNAME = WebConfigurationManager.AppSettings["SystemAccountUsername"];

        /// <summary>
        /// The password of the SharePoint account to be used for system administrative tasks.
        /// </summary>
        private static string SYSTEM_ACCOUNT_PASSWORD = WebConfigurationManager.AppSettings["SystemAccountPassword"];

        /// <summary>
        /// Client context for performing administrative actions.
        /// </summary>
        private static ClientContext m_Context = null;

        /// <summary>
        /// Gets an initialised SharePoint ClientContext with administrative privileges if one exists, or creates a new one.
        /// </summary>
        /// <returns>SharePoint ClientContext with administrative privileges.</returns>
        public static ClientContext GetAdministrativeContext()
        {
            if (m_Context == null)
            {
                m_Context = InitialiseContext();
            }

            return m_Context;
        }

        /// <summary>
        /// Initialises a new ClientContext with administrative privileges.
        /// </summary>
        /// <returns>A new ClientContext with administrative privileges.</returns>
        private static ClientContext InitialiseContext()
        {
            var context = new ClientContext(SharePointHelper.SHAREPOINT_URL);

            context.AuthenticationMode = ClientAuthenticationMode.FormsAuthentication;
            context.FormsAuthenticationLoginInfo = new FormsAuthenticationLoginInfo(SYSTEM_ACCOUNT_LOGINNAME, SYSTEM_ACCOUNT_PASSWORD);

            return context;
        }

        /// <summary>
        /// Adds the passed user to the applications SharePoint site as an owner.
        /// </summary>
        /// <param name="userName">Username of the user to add to the site.</param>
        public static void AddUserToSiteAsOwner(string logonName)
        {
            var context = GetAdministrativeContext();

            var user = context.Web.EnsureUser(logonName);
            context.Web.SiteUsers.AddUser(user);

            var ownerGroup = context.Web.AssociatedOwnerGroup;
            ownerGroup.Users.AddUser(user);

            context.ExecuteQuery();
        }

        //TODO: Finish this for groups/roles integration in SharePoint.
        public static void CreateGroupSite(string title, string description)
        {
            using (var context = GetAdministrativeContext())
            {
                var containerWeb = GetContainerWeb(context, "Groups");
                context.LoadAndExecute(containerWeb);

                var webCreationInformation = new WebCreationInformation
                {
                    Title = title,
                    Description = description,
                    WebTemplate = SharePointSiteDefinitions.CONFIGURATION_GROUP_SITE,
                    Url = SharePointHelper.GetUrlOfString(title),
                    UseSamePermissionsAsParentSite = true
                };

                containerWeb.Webs.Add(webCreationInformation);
                context.ExecuteQuery();
            }
        }

        private static Web GetContainerWeb(ClientContext baseContext, string containerName)
        {
            if (!baseContext.Web.IsObjectPropertyInstantiated("Webs"))
            {
                baseContext.LoadAndExecute(baseContext.Web.Webs);
            }
            
            return baseContext.Web.Webs.First(web => web.Title == containerName);
        }

        /// <summary>
        /// Renames a SharePoint site title and URL based on an existing title.
        /// </summary>
        /// <param name="oldTitle">The title of the existing SharePoint site.</param>
        /// <param name="newTitle">The new title for the existing SharePoint site.</param>
        public static void RenameSite(string oldTitle, string newTitle)
        {
            var context = GetAdministrativeContext();

            var webs = context.Web.Webs;
            context.Load(webs);
            context.ExecuteQuery();

            var existingWeb = webs.First(w => w.Title == oldTitle);
            existingWeb.Title = newTitle;
            existingWeb.ServerRelativeUrl = SharePointHelper.GetUrlOfString(newTitle);
            existingWeb.Update();

            context.ExecuteQuery();
        }
    }
}
