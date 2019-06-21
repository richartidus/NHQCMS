using System;
using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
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
        /// Create a SharePoint <see cref="List"/>, using the provided <see cref="ListCreationInformation"/> and <see cref="Web"/>.
        /// </summary>
        /// <param name="web">The <see cref="Web"/> to create the <see cref="List"/> within.</param>
        /// <param name="creationInformation">The creation information for the new <see cref="List"/>.</param>
        /// <returns>Created SharePoint <see cref="List"/></returns>
        public List CreateList(Web web, ListCreationInformation creationInformation)
        {
            var createdList = web.Lists.Add(creationInformation);
            _sharePointContext.ExecuteQuery();

            return createdList;
        }

        /// <summary>
        /// Retrieve a <see cref="List"/> by its name, within a <see cref="Web"/>.
        /// </summary>
        /// <param name="webToSearch">The <see cref="Web"/> to search <see cref="List"/> for.</param>
        /// <param name="listName">The name of the list to retrieve.</param>
        /// <returns>List, retrieved via its name.</returns>
        public List GetListByName(Web webToSearch, string listName)
        {
            _sharePointContext.Load(webToSearch, web => web.Lists);
            _sharePointContext.ExecuteQuery();
            var list = webToSearch.Lists.GetByTitle(listName);
            _sharePointContext.Load(list.Fields);
            _sharePointContext.ExecuteQuery();

            return list;
        }

        /// <summary>
        /// Retrieve all of the <see cref="ListItem"/> entities within a <see cref="List"/>.
        /// </summary>
        /// <param name="list">The <see cref="List"/> to retrieve items from.</param>
        /// <param name="camlQuery">The query to use to retrieve list items.</param>
        /// <returns>All the <see cref="ListItem"/> entities within a <see cref="List"/>.</returns>
        public ListItemCollection GetListItemsInList(List list, CamlQuery camlQuery)
        {
            var listItems = list.GetItems(camlQuery);
            _sharePointContext.Load(listItems);
            _sharePointContext.ExecuteQuery();

            return listItems;
        }

        /// <summary>
        /// Retrieve a <see cref="ListItem"/> via its <see cref="ListItem.Id"/> property.
        /// </summary>
        /// <param name="list">The <see cref="List"/> to retrieve items from.</param>
        /// <param name="id">The <see cref="ListItem.Id"/> to use to retrieve.</param>
        /// <returns>A <see cref="ListItem"/> entity, retrieved using its <see cref="ListItem.Id"/>.</returns>
        public ListItem GetListItemById(List list, int id)
        {
            var item = list.GetItemById(id);
            _sharePointContext.Load(item);
            _sharePointContext.ExecuteQuery();

            return item;
        }

        /// <summary>
        /// Updates a <see cref="ListItem"/> via the context, and updates the context.
        /// </summary>
        /// <param name="item">Item to add to the context.</param>
        public void UpdateListItem(ListItem item)
        {
            item.Update();
            _sharePointContext.ExecuteQuery();
        }

        /// <summary>
        /// Deletes a <see cref="ListItem"/> from the SharePoint.
        /// </summary>
        /// <param name="item">Item to delete.</param>
        public void DeleteListItem(ListItem item)
        {
            item.DeleteObject();
            _sharePointContext.ExecuteQuery();
        }

        /// <summary>
        /// Gets the <see cref="Web"/> for a <see cref="DocumentOwner"/>.
        /// </summary>
        /// <param name="documentOwner"><see cref="DocumentOwner"/> to get the web for.</param>
        /// <returns>The <see cref="Web"/> for the <see cref="DocumentOwner"/>.</returns>
        public Web GetDocumentOwnerWeb(DocumentOwner documentOwner)
        {
            var containerWeb = GetContainerWeb(documentOwner.GetType());

            _sharePointContext.Load(containerWeb, web => web.Webs);
            _sharePointContext.ExecuteQuery();

            var documentOwnerWeb = containerWeb.Webs.FirstOrDefault(web => web.Title == documentOwner.Name);
            if (documentOwnerWeb == null)
            {
                documentOwnerWeb = CreateDocumentOwnerWeb(documentOwner);
            }

            return documentOwnerWeb;
        }

        /// <summary>
        /// Returns a boolean value as to whether a <see cref="List"/> exists within the provided <see cref="Web"/>.
        /// </summary>
        /// <param name="webToSearch">Web to search <see cref="List"/> for.</param>
        /// <param name="listName">Name of the <see cref="List"/> to search for.</param>
        /// <returns>Boolean value as to whether a <see cref="List"/> exists.</returns>
        public bool ListExistsInWeb(Web webToSearch, string listName)
        {
            _sharePointContext.Load(webToSearch, web => web.Lists);
            _sharePointContext.ExecuteQuery();

            return webToSearch.Lists.Any(list => list.Title == listName);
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
        /// Renames the <see cref="Web"/> for a <see cref="DocumentOwner"/>.
        /// </summary>
        /// <param name="updatedDocumentOwner">The updated <see cref="DocumentOwner"/>.</param>
        /// <param name="currentName">The title of the existing SharePoint site to rename.</param>
        public void RenameDocumentOwnerWeb(DocumentOwner updatedDocumentOwner, string currentName)
        {
            // Has the name been updated?
            if (currentName != updatedDocumentOwner.Name)
            {
                // Get container where the Web is located.
                var containerWeb = GetContainerWeb(updatedDocumentOwner.GetType());
               _sharePointContext.Load(containerWeb, web => web.Webs);
                _sharePointContext.ExecuteQuery();

                // Fetch the current Web to update.
                var documentOwnerWeb = containerWeb.Webs.First(web => web.Title == currentName);

                // Make sure renamed Web doesn't already exist.
                if (containerWeb.Webs.Any(web => web.Title == updatedDocumentOwner.Name))
                {
                    throw new DocumentOwnerWebExistsException(updatedDocumentOwner.Name);
                }

                // Update the details.
                documentOwnerWeb.Title = updatedDocumentOwner.Name;
                documentOwnerWeb.ServerRelativeUrl = SharePointHelper.GetUrlOfString(updatedDocumentOwner.Name);
                documentOwnerWeb.Description = $"Site for {updatedDocumentOwner.Name} draft documents within the NATO CMS application.";

                // Apply the update.
                documentOwnerWeb.Update();
                _sharePointContext.ExecuteQuery();
            }
        }

        /// <summary>
        /// Retrieve the <see cref="Web"/> that is considered the root.
        /// </summary>
        /// <returns>Root <see cref="Web"/> object. </returns>
        public Web GetRootWeb()
        {
            _sharePointContext.Load(_sharePointContext.Web);
            _sharePointContext.ExecuteQuery();

            return _sharePointContext.Web;
        }

        /// <summary>
        /// Gets the <see cref="Web"/> for a <see cref="Group"/>.
        /// </summary>
        /// <param name="group"><see cref="Group"/> to get the web for.</param>
        /// <returns>The <see cref="Web"/> for the <see cref="Group"/>.</returns>
        public Web GetGroupWeb(Group group)
        {
            var containerWeb = GetContainerWeb(group.GetType());

            var groupName = group.Name;

            var matchingGroupWebs = containerWeb.Context.LoadQuery(
                containerWeb.Webs.Where(web => web.Title == groupName));
            containerWeb.Context.ExecuteQuery();

            return matchingGroupWebs.Single();
        }

        /// <summary>
        /// Gets the <see cref="List"/> that stores the <see cref="DocumentOwner"/>'s draft <see cref="Revision"/>s for a <see cref="Group"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to use.</param>
        /// <returns>The <see cref="List"/> that stores the <see cref="DocumentOwner"/>'s draft <see cref="Revision"/>s for a <see cref="Group"/>.</returns>
        public List GetDraftRevisionList(Revision revision)
        {
            string draftRevisionListTitle = DraftRevisionListTitle(revision);

            // Fetch the web that the draft revision's document owner.
            var ownerWeb = GetDocumentOwnerWeb(revision.Document.Originator);

            // Fetch the draft revision list from the owner web.
            _sharePointContext.Load(ownerWeb, web => web.Lists);
            _sharePointContext.ExecuteQuery();
            var draftRevisionList = ownerWeb.Lists.FirstOrDefault(web => web.Title == draftRevisionListTitle);

            // Does the draft revision list not exist?
            if (draftRevisionList == null)
            {
                // Create it on the fly.
                draftRevisionList = CreateDraftRevisionList(ownerWeb, draftRevisionListTitle);
            }

            // Fetch the files within the list.
            _sharePointContext.Load(draftRevisionList.RootFolder.Files);
            _sharePointContext.ExecuteQuery();

            return draftRevisionList;
        }

        /// <summary>
        /// Gets the <see cref="List"/> that stores the published <see cref="Revision"/>s for a <see cref="Group"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to use.</param>
        /// <returns>The <see cref="List"/> that stores the published <see cref="Revision"/>s for a <see cref="Group"/>.</returns>
        public List GetPublishedRevisionList(Revision revision)
        {
            string publishedRevisionListTitle = PublishedRevisionListTitle(revision);

            // Fetch the web that the published revision's group.
            var ownerWeb = GetGroupWeb(revision.Document.Group);

            // Fetch the published revision list from the owner web.
            _sharePointContext.Load(ownerWeb, web => web.Lists);
            _sharePointContext.ExecuteQuery();
            var publishedRevisionList = ownerWeb.Lists.FirstOrDefault(web => web.Title == publishedRevisionListTitle);

            // Does the published revision list not exist?
            if (publishedRevisionList == null)
            {
                // Create it on the fly.
                publishedRevisionList = CreatePublishedRevisionList(ownerWeb, publishedRevisionListTitle);
            }

            // Fetch the files within the list.
            _sharePointContext.Load(publishedRevisionList.RootFolder.Files);
            _sharePointContext.ExecuteQuery();

            return publishedRevisionList;
        }

        /// <summary>
        /// Gets the draft <see cref="Revision"/> <see cref="List"/> title.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to use.</param>
        /// <returns>The draft <see cref="Revision"/> <see cref="List"/> title.</returns>
        public string DraftRevisionListTitle(Revision revision)
        {
            var listTitle = $"{revision.Document.Group.Name} Drafts";

            if (revision.Meeting != null)
            {
                listTitle = $"{listTitle} (Meeting {revision.Meeting.Number})";
            }

            return listTitle;
        }

        /// <summary>
        /// Gets the published <see cref="Revision"/> <see cref="List"/> title.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to use.</param>
        /// <returns>The published <see cref="Revision"/> <see cref="List"/> title.</returns>
        public string PublishedRevisionListTitle(Revision revision)
        {
            var listTitle = "Published Revisions";

            if (revision.Meeting != null)
            {
                listTitle = $"{listTitle} (Meeting {revision.Meeting.Number})";
            }

            return listTitle;
        }

        /// <summary>
        /// Gets the title of the container <see cref="Web"/> for the passed <see cref="DocumentOwner"/> type.
        /// </summary>
        /// <param name="ownerType">Type of <see cref="DocumentOwner"/> to get the SharePoint web title of.</param>
        /// <remarks>ONLY USED BY DMT, REMOVE ONCE NO MORE DMT!</remarks>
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

            if (ownerType == typeof(MultinationalOrganisation) || ownerType.BaseType == typeof(MultinationalOrganisation))
            {
                return "Other NATO / Non-NATO Organisation";
            }

            throw new NotImplementedException($"Getting container site name for '{ownerType}' is not implemented.");
        }

        /// <summary>
        /// Gets the container <see cref="Web"/> for a specific type of <see cref="DocumentOwner"/>.
        /// </summary>
        /// <param name="entityType">Type of the <see cref="DocumentOwner"/> to get the container of.</param>
        /// <returns>Container <see cref="Web"/> for provided type.</returns>
        private Web GetContainerWeb(Type entityType)
        {
            var containerTitle = GetContainerTitle(entityType);

            var containerWebForType = _sharePointContext.LoadQuery(
                _sharePointContext.Web.Webs.Where(web => web.Title == containerTitle));
            _sharePointContext.ExecuteQuery();

            var containerWeb = containerWebForType.SingleOrDefault();

            // If site doesn't exist, create it.
            if (containerWeb == default(Web))
            {
                // Define how the new SharePoint Web should be.
                var webCreationInformation = new WebCreationInformation
                {
                    Title = containerTitle,
                    Description = $"Container site for {containerTitle} within the NATO CMS application.",
                    WebTemplate = SharePointSiteDefinitions.CONFIGURATION_SITE_COLLECTION,
                    Url = SharePointHelper.GetUrlOfString(containerTitle),
                    UseSamePermissionsAsParentSite = true
                };

                // Add the Web to the container site and ExecuteQuery to commit the new Web.
                containerWeb = _sharePointContext.Web.Webs.Add(webCreationInformation);
                _sharePointContext.ExecuteQuery();

                // If null the creation failed; throw exception.
                if (containerWeb == null)
                {
                    throw new WebCreationException(webCreationInformation.Title);
                }
            }

            return containerWeb;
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

            if (containerType == typeof(MultinationalOrganisation) || containerType.BaseType == typeof(MultinationalOrganisation))
            {
                return "Other NATO / Non-NATO Organisation";
            }

            if (containerType == typeof(AdditionalAccountRole) || containerType.BaseType == typeof(AdditionalAccountRole))
            {
                return "AdditionalAccountRole";
            }

            throw new NotImplementedException($"Getting container site name for '{containerType}' is not implemented.");
        }

        /// <summary>
        /// Create a <see cref="List"/> to store the <see cref="DocumentOwner"/>'s draft <see cref="Revision"/>s for a <see cref="Group"/>.
        /// </summary>
        /// <param name="web">The <see cref="Web"/> to create the <see cref="List"/> within.</param>
        /// <param name="listName">The <see cref="List"/> name to use.</param>
        /// <returns>The created <see cref="List"/>.</returns>
        private List CreateDraftRevisionList(Web web, string listName)
        {
            const string documentRevisionListFeatureId = "851133EC-6716-42B2-98C1-33C4A0A6F7E4";

            var listCreationInformation = new ListCreationInformation
            {
                Title = listName,
                Url = SharePointHelper.GetUrlOfString(listName),
                TemplateFeatureId = Guid.Parse(documentRevisionListFeatureId),
                TemplateType = SharePointListDefinitions.DraftRevisionsTypeId
            };

            var createdList = web.Lists.Add(listCreationInformation);
            _sharePointContext.ExecuteQuery();

            return createdList;
        }

        /// <summary>
        /// Create a <see cref="List"/> to store the <see cref="DocumentOwner"/>'s published <see cref="Revision"/>s for a <see cref="Group"/>.
        /// </summary>
        /// <param name="web">The <see cref="Web"/> to create the <see cref="List"/> within.</param>
        /// <param name="listName">The <see cref="List"/> name to use.</param>
        /// <returns>The created <see cref="List"/>.</returns>
        private List CreatePublishedRevisionList(Web web, string listName)
        {
            const string documentRevisionListFeatureId = "851133EC-6716-42B2-98C1-33C4A0A6F7E4";

            var listCreationInformation = new ListCreationInformation
            {
                Title = listName,
                Url = SharePointHelper.GetUrlOfString(listName),
                TemplateFeatureId = Guid.Parse(documentRevisionListFeatureId),
                TemplateType = SharePointListDefinitions.PublishedRevisionsTypeId
            };

            var createdList = web.Lists.Add(listCreationInformation);
            _sharePointContext.ExecuteQuery();

            return createdList;
        }
    }
}
