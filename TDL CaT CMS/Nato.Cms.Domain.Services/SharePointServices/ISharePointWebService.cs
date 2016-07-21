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