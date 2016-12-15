using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Group = Nato.Cms.Domain.Models.Group;

namespace Nato.Cms.Domain.Services.SharePointServices
{
    /// <summary>
    /// Interface for services that work with SharePoint <see cref="Web"/>s.
    /// </summary>
    public interface ISharePointWebService
    {
        /// <summary>
        /// Checks whether a user is correctly associated to the site users.
        /// </summary>
        /// <param name="email">The user's email to check.</param>
        /// <returns>Whether they are associated.</returns>
        bool CheckSiteUser(string email);

        /// <summary>
        /// Adds a user to the site users.
        /// </summary>
        /// <param name="email">The user's email to add.</param>
        void AddSiteUser(string email);

        /// <summary>
        /// Checks whether a user is correctly associated to the owners group.
        /// </summary>
        /// <param name="email">The user's email to check.</param>
        /// <returns>Whether they are associated.</returns>
        bool CheckOwnerGroup(string email);

        /// <summary>
        /// Adds a user to the owners group.
        /// </summary>
        /// <param name="email">The user's email to add.</param>
        void AddOwnerGroup(string email);

        /// <summary>
        /// Gets the <see cref="Web"/> for a <see cref="DocumentOwner"/>.
        /// </summary>
        /// <param name="documentOwner"><see cref="DocumentOwner"/> to get the web for.</param>
        /// <returns>The <see cref="Web"/> for the <see cref="DocumentOwner"/>.</returns>
        Web GetDocumentOwnerWeb(DocumentOwner documentOwner);

        /// <summary>
        /// Creates a <see cref="Web"/> for the provided <see cref="DocumentOwner"/>.
        /// </summary>
        /// <param name="documentOwner">Owner to create web for.</param>
        /// <returns>The created <see cref="Web"/>.</returns>
        Web CreateDocumentOwnerWeb(DocumentOwner documentOwner);

        /// <summary>
        /// Create a SharePoint <see cref="List"/>, using the provided <see cref="ListCreationInformation"/> and <see cref="Web"/>.
        /// </summary>
        /// <param name="web">The <see cref="Web"/> to create the <see cref="List"/> within.</param>
        /// <param name="creationInformation">The creation information for the new <see cref="List"/>.</param>
        /// <returns>Created SharePoint <see cref="List"/></returns>
        List CreateList(Web web, ListCreationInformation creationInformation);

        /// <summary>
        /// Renames the <see cref="Web"/> for a <see cref="DocumentOwner"/>.
        /// </summary>
        /// <param name="updatedDocumentOwner">The updated <see cref="DocumentOwner"/>.</param>
        /// <param name="currentName">The title of the existing SharePoint site to rename.</param>
        void RenameDocumentOwnerWeb(DocumentOwner updatedDocumentOwner, string currentName);

        /// <summary>
        /// Gets the <see cref="Web"/> for a <see cref="Group"/>.
        /// </summary>
        /// <param name="group"><see cref="Group"/> to get the web for.</param>
        /// <returns>The web for the <see cref="Group"/>.</returns>
        Web GetGroupWeb(Group group);

        /// <summary>
        /// Retrieves the root <see cref="Web"/>.
        /// </summary>
        /// <returns>The root <see cref="Web"/> object.</returns>
        Web GetRootWeb();

        /// <summary>
        /// Retrieve a <see cref="List"/> by its name.
        /// </summary>
        /// <param name="web">Web to search list in.</param>
        /// <param name="listName">The name of the list to retrieve.</param>
        /// <returns>List, retrieved via its name.</returns>
        List GetListByName(Web web, string listName);

        /// <summary>
        /// Adds a <see cref="ListItem"/> to the context, and updates the context.
        /// </summary>
        /// <param name="item">Item to add to the context.</param>
        void UpdateListItem(ListItem item);

        /// <summary>
        /// Deletes a <see cref="ListItem"/> from the SharePoint.
        /// </summary>
        /// <param name="item">Item to delete.</param>
        void DeleteListItem(ListItem item);

        /// <summary>
        /// Gets the <see cref="List"/> that stores the <see cref="DocumentOwner"/>'s draft <see cref="Revision"/>s for a <see cref="Group"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to use.</param>
        /// <returns>The <see cref="List"/> that stores the <see cref="DocumentOwner"/>'s draft <see cref="Revision"/>s for a <see cref="Group"/>.</returns>
        List GetDraftRevisionList(Revision revision);

        /// <summary>
        /// Gets the <see cref="List"/> that stores the published <see cref="Revision"/>s for a <see cref="Group"/>.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to use.</param>
        /// <returns>The <see cref="List"/> that stores the published <see cref="Revision"/>s for a <see cref="Group"/>.</returns>
        List GetPublishedRevisionList(Revision revision);

        /// <summary>
        /// Retrieve all of the <see cref="ListItem"/> entities within a <see cref="List"/>.
        /// </summary>
        /// <param name="list">The <see cref="List"/> to retrieve items from.</param>
        /// <param name="camlQuery">The query to use to retrieve list items.</param>
        /// <returns>All the <see cref="ListItem"/> entities within a <see cref="List"/>.</returns>
        ListItemCollection GetListItemsInList(List list, CamlQuery camlQuery);

        /// <summary>
        /// Retrieve a <see cref="ListItem"/> via its <see cref="ListItem.Id"/> property.
        /// </summary>
        /// <param name="list">The <see cref="List"/> to retrieve items from.</param>
        /// <param name="id">The <see cref="ListItem.Id"/> to use to retrieve.</param>
        /// <returns>A <see cref="ListItem"/> entity, retrieved using its <see cref="ListItem.Id"/>.</returns>
        ListItem GetListItemById(List list, int id);

        /// <summary>
        /// Gets the draft <see cref="Revision"/> <see cref="List"/> title.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to use.</param>
        /// <returns>The draft <see cref="Revision"/> <see cref="List"/> title.</returns>
        string DraftRevisionListTitle(Revision revision);

        /// <summary>
        /// Gets the published <see cref="Revision"/> <see cref="List"/> title.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to use.</param>
        /// <returns>The published <see cref="Revision"/> <see cref="List"/> title.</returns>
        string PublishedRevisionListTitle(Revision revision);

        /// <summary>
        /// Returns a boolean value as to whether a <see cref="List"/> exists within the provided <see cref="Web"/>.
        /// </summary>
        /// <param name="webToSearch">Web to search <see cref="List"/> for.</param>
        /// <param name="listName">Name of the <see cref="List"/> to search for.</param>
        /// <returns>Boolean value as to whether a <see cref="List"/> exists.</returns>
        bool ListExistsInWeb(Web webToSearch, string listName);
    }
}
