using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;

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
        /// Creates a <see cref="Web"/> for the provided <see cref="DocumentOwner"/>.
        /// </summary>
        /// <param name="documentOwner">Owner to create web for.</param>
        /// <returns>The created <see cref="Web"/>.</returns>
        Web CreateDocumentOwnerWeb(DocumentOwner documentOwner);

        /// <summary>
        /// Gets the <see cref="Web"/> for a <see cref="DocumentOwner"/>.
        /// </summary>
        /// <param name="documentOwner"><see cref="DocumentOwner"/> to get the web for.</param>
        /// <returns>The web for the <see cref="DocumentOwner"/>.</returns>
        Web GetDocumentOwnerWeb(DocumentOwner documentOwner);
    }
}