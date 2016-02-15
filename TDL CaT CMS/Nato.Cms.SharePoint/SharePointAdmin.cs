using System.Linq;
using System.Web.Configuration;
using Microsoft.SharePoint.Client;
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
        /// The user name of the SharePoint account to be used for system administrative tasks.
        /// </summary>
        private static readonly string SYSTEM_ACCOUNT_LOGINNAME =
            WebConfigurationManager.AppSettings["SystemAccountUsername"];

        /// <summary>
        /// The password of the SharePoint account to be used for system administrative tasks.
        /// </summary>
        private static readonly string SYSTEM_ACCOUNT_PASSWORD =
            WebConfigurationManager.AppSettings["SystemAccountPassword"];

        /// <summary>
        /// Client context for performing administrative actions.
        /// </summary>
        private static ClientContext m_context;

        /// <summary>
        /// Gets an initialised SharePoint ClientContext with administrative privileges if one exists, or creates a new one.
        /// </summary>
        /// <returns>SharePoint ClientContext with administrative privileges.</returns>
        private static ClientContext GetAdministrativeContext()
        {
            if (m_context == null)
            {
                m_context = InitialiseContext();
            }

            return m_context;
        }

        /// <summary>
        /// Initialises a new ClientContext with administrative privileges.
        /// </summary>
        /// <returns>A new ClientContext with administrative privileges.</returns>
        private static ClientContext InitialiseContext()
        {
            var context = new ClientContext(SharePointHelper.SHAREPOINT_URL)
            {
                AuthenticationMode = ClientAuthenticationMode.FormsAuthentication, 
                FormsAuthenticationLoginInfo = new FormsAuthenticationLoginInfo(
                    SYSTEM_ACCOUNT_LOGINNAME, 
                    SYSTEM_ACCOUNT_PASSWORD)
            };

            return context;
        }

        /// <summary>
        /// Adds the passed user to the applications SharePoint site as an owner.
        /// </summary>
        /// <param name="logonName">User name of the user to add to the site.</param>
        public static void AddUserToSiteAsOwner(string logonName)
        {
            var context = GetAdministrativeContext();

            var user = context.Web.EnsureUser(logonName);
            context.Web.SiteUsers.AddUser(user);

            var ownerGroup = context.Web.AssociatedOwnerGroup;
            ownerGroup.Users.AddUser(user);

            context.ExecuteQuery();
        }

        /// <summary>
        /// Creates a SharePoint site within the group container site.
        /// TODO: Finish this for groups/roles integration in SharePoint.
        /// </summary>
        /// <param name="title">The title for the SharePoint site.</param>
        /// <param name="description">A description for the SharePoint site.</param>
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

        /// <summary>
        /// Renames a SharePoint site within the group container site.
        /// </summary>
        /// <param name="currentTitle">The title of the existing SharePoint site.</param>
        /// <param name="newTitle">The new title for the existing SharePoint site.</param>
        /// <param name="newDescription">A new description for the site.</param>
        public static void RenameGroupSite(string currentTitle, string newTitle, string newDescription = null)
        {
            using (var context = GetAdministrativeContext())
            {
                var containerWeb = GetContainerWeb(context, "Groups");
                context.LoadAndExecute(containerWeb);
                context.LoadAndExecute(containerWeb.Webs);

                var existingWeb = containerWeb.Webs.First(web => web.Title == currentTitle);
                existingWeb.Title = newTitle;
                existingWeb.ServerRelativeUrl = SharePointHelper.GetUrlOfString(newTitle);

                if (newDescription != null)
                {
                    existingWeb.Description = newDescription;
                }

                existingWeb.Update();
                context.ExecuteQuery();
            }
        }

        /// <summary>
        /// Gets the requested container web from a base context.
        /// </summary>
        /// <param name="baseContext">ClientContext in the context of the NCMS top-level site.</param>
        /// <param name="containerName">The name of the container site to get.</param>
        /// <returns>The requested container site.</returns>
        private static Web GetContainerWeb(ClientContext baseContext, string containerName)
        {
            // Only load Webs if they aren't already loaded.
            if (!baseContext.Web.IsObjectPropertyInstantiated("Webs"))
            {
                baseContext.LoadAndExecute(baseContext.Web.Webs);
            }

            return baseContext.Web.Webs.First(web => web.Title == containerName);
        }
    }
}
