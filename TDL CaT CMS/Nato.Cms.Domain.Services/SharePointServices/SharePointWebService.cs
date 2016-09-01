using System;
using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.SharePointServices.Exceptions;
using Nato.Cms.SharePoint;
using Group = Nato.Cms.Domain.Models.Group;

namespace Nato.Cms.Domain.Services.SharePointServices
{
    /// <summary>
    /// Service for working with SharePoint webs.
    /// </summary>
    public class SharePointWebService : ISharePointWebService
    {
        /// <summary>
        /// Context to use when communicating with SharePoint.
        /// </summary>
        private readonly ClientContext _sharePointContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="SharePointWebService"/> class.
        /// </summary>
        /// <param name="sharePointContext">Context to use when communicating with SharePoint.</param>
        public SharePointWebService(ClientContext sharePointContext)
        {
            _sharePointContext = sharePointContext;
        }

        /// <summary>
        /// Checks whether a user is correctly associated to the site users.
        /// </summary>
        /// <param name="email">The user's email to check.</param>
        /// <returns>Whether they are associated.</returns>
        public bool CheckSiteUser(string email)
        {
            var siteUsers = _sharePointContext.Web.SiteUsers;
            _sharePointContext.Load(siteUsers);
            _sharePointContext.ExecuteQuery();

            return siteUsers.Any(siteUser => siteUser.UserId != null && siteUser.UserId.NameId == email);
        }

        /// <summary>
        /// Adds a user to the site users.
        /// </summary>
        /// <param name="email">The user's email to add.</param>
        public void AddSiteUser(string email)
        {
            var user = _sharePointContext.Web.EnsureUser(email);
            _sharePointContext.Web.SiteUsers.AddUser(user);
            _sharePointContext.ExecuteQuery();
        }

        /// <summary>
        /// Checks whether a user is correctly associated to the owners group.
        /// </summary>
        /// <param name="email">The user's email to check.</param>
        /// <returns>Whether they are associated.</returns>
        public bool CheckOwnerGroup(string email)
        {
            var ownerGroupUsers = _sharePointContext.Web.AssociatedOwnerGroup.Users;
            _sharePointContext.Load(ownerGroupUsers);
            _sharePointContext.ExecuteQuery();

            return ownerGroupUsers.Any(ownerGroupUser => ownerGroupUser.UserId != null && ownerGroupUser.UserId.NameId == email);
        }

        /// <summary>
        /// Adds a user to the owners group.
        /// </summary>
        /// <param name="email">The user's email to add.</param>
        public void AddOwnerGroup(string email)
        {
            var user = _sharePointContext.Web.EnsureUser(email);
            var ownerGroup = _sharePointContext.Web.AssociatedOwnerGroup;
            ownerGroup.Users.AddUser(user);
            _sharePointContext.ExecuteQuery();
        }

        /// <summary>
        /// Creates a <see cref="Web"/> for the provided <see cref="DocumentOwner"/>.
        /// </summary>
        /// <param name="documentOwner">Owner to create web for.</param>
        /// <returns>The created <see cref="Web"/>.</returns>
        public Web CreateDocumentOwnerWeb(DocumentOwner documentOwner)
        {
            // Get container the new Web will be added to.
            var containerWeb = GetContainerWeb(documentOwner.GetType());
            _sharePointContext.Load(containerWeb, web => web.Webs);
            _sharePointContext.ExecuteQuery();

            // Make sure Web doesn't already exist.
            if (containerWeb.Webs.Any(web => web.Title == documentOwner.Name))
            {
                throw new DocumentOwnerWebExistsException(documentOwner.Name);
            }

            // Define how the new SharePoint Web should be.
            var webCreationInformation = new WebCreationInformation
            {
                Title = documentOwner.Name,
                Description = $"Site for {documentOwner.Name} draft documents within the NATO CMS application.",
                WebTemplate = SharePointSiteDefinitions.CONFIGURATION_SITE_COLLECTION,
                Url = SharePointHelper.GetUrlOfString(documentOwner.Name),
                UseSamePermissionsAsParentSite = true
            };

            // Add the Web to the container site and ExecuteQuery to commit the new Web.
            var createdWeb = containerWeb.Webs.Add(webCreationInformation);
            _sharePointContext.ExecuteQuery();

            // If null the creation failed; throw exception.
            if (createdWeb == null)
            {
                throw new WebCreationException(webCreationInformation.Title);
            }

            return createdWeb;
        }

        /// <summary>
        /// Gets the <see cref="Web"/> for a <see cref="DocumentOwner"/>.
        /// </summary>
        /// <param name="documentOwner"><see cref="DocumentOwner"/> to get the web for.</param>
        /// <returns>The web for the <see cref="DocumentOwner"/>.</returns>
        public Web GetDocumentOwnerWeb(DocumentOwner documentOwner)
        {
            var containerWeb = GetContainerWeb(documentOwner.GetType());

            _sharePointContext.Load(containerWeb, web => web.Webs);
            _sharePointContext.ExecuteQuery();

            return containerWeb.Webs.First(web => web.Title == documentOwner.Name);
        }

        /// <summary>
        /// Gets the <see cref="Web"/> for a <see cref="Group"/>.
        /// </summary>
        /// <param name="group"><see cref="Group"/> to get the web for.</param>
        /// <returns>The web for the <see cref="Group"/>.</returns>
        public Web GetGroupWeb(Group group)
        {
            var groupWeb = GetContainerWeb(group.GetType());

            _sharePointContext.Load(groupWeb, web => web.Webs);
            _sharePointContext.ExecuteQuery();

            return groupWeb.Webs.First(web => web.Title == group.Name);
        }

        /// <summary>
        /// Gets the server relative URL for the <see cref="Web"/>.
        /// </summary>
        /// <param name="siteWeb">The <see cref="Web"/> to lookup.</param>
        /// <returns>The server relative URL for the <see cref="Web"/>.</returns>
        public string GetServerRelativeUrl(Web siteWeb)
        {
            _sharePointContext.Load(siteWeb, web => web.ServerRelativeUrl);
            _sharePointContext.ExecuteQuery();

            return siteWeb.ServerRelativeUrl;
        }

        /// <summary>
        /// Gets the container <see cref="Web"/> for a specific type of <see cref="DocumentOwner"/>.
        /// </summary>
        /// <param name="entityType">Type of the <see cref="DocumentOwner"/> to get the container of.</param>
        /// <returns>Container <see cref="Web"/> for provided type.</returns>
        private Web GetContainerWeb(Type entityType)
        {
            var containerWebs = _sharePointContext.Web.Webs;

            _sharePointContext.Load(containerWebs);
            _sharePointContext.ExecuteQuery();

            var containerTitle = GetContainerTitle(entityType);
            return containerWebs.First(web => web.Title == containerTitle);
        }

        /// <summary>
        /// Gets the title of the container <see cref="Web"/> for the passed type.
        /// </summary>
        /// <param name="containerType">Type of container to get the SharePoint web title of.</param>
        /// <returns>The title of the container <see cref="Web"/> for the entity.</returns>
        private string GetContainerTitle(Type containerType)
        {
            if (containerType.IsSubclassOf(typeof(Group)) == false && containerType.IsSubclassOf(typeof(DocumentOwner)) == false)
            {
                throw new ArgumentException($"Type must be child of {nameof(Group)} or {nameof(DocumentOwner)}.");
            }

            if (containerType.IsSubclassOf(typeof(Group)))
            {
                return "Groups";
            }

            if (containerType == typeof(Nation) || containerType.BaseType == typeof(Nation))
            {
                return "Nations";
            }

            if (containerType == typeof(SupportStaff) || containerType.BaseType == typeof(SupportStaff))
            {
                return "Support Staffs";
            }

            if (containerType == typeof(NatoBody) || containerType.BaseType == typeof(NatoBody))
            {
                return "NATO Bodies";
            }

            throw new NotImplementedException($"Getting container site name for '{containerType}' is not implemented.");
        }

        /// <summary>
        /// Gets the title of the container <see cref="Web"/> for the passed <see cref="DocumentOwner"/> type.
        /// </summary>
        /// <param name="ownerType">Type of <see cref="DocumentOwner"/> to get the SharePoint web title of.</param>
        /// <returns>The title of the container <see cref="Web"/> for the entity.</returns>
        public static string GetDocumentOwnerContainerTitle(Type ownerType)
        {
            if (ownerType.IsSubclassOf(typeof(DocumentOwner)) == false)
            {
                throw new ArgumentException($"Type must be a child of {nameof(DocumentOwner)}.");
            }

            if (ownerType == typeof(Nation) || ownerType.BaseType == typeof(Nation))
            {
                return "Nations";
            }

            if (ownerType == typeof(SupportStaff) || ownerType.BaseType == typeof(SupportStaff))
            {
                return "Support Staffs";
            }

            if (ownerType == typeof(NatoBody) || ownerType.BaseType == typeof(NatoBody))
            {
                return "NATO Bodies";
            }

            throw new NotImplementedException($"Getting container site name for '{ownerType}' is not implemented.");
        }
    }
}
