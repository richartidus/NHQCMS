using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// SharePoint helper functions.
    /// </summary>
    public class SharePointDocumentHelper
    {
        /// <summary>
        /// Gets whether the document is checked out to the user.
        /// </summary>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        /// <param name="document">The <see cref="Document"/> to lookup.</param>
        /// <param name="userToCheck">The <see cref="User"/> to check.</param>
        /// <returns>Whether the document is checked out to the user.</returns>
        public static bool DocumentIsCheckedOutToUser(IDocumentRevisionService documentRevisionService, Document document, User userToCheck)
        {
            // Fetch the checked out user.
            var checkedOutCmsUser = documentRevisionService.DraftCheckedOutTo(document.GetLatestCreatedRevision());

            return checkedOutCmsUser != null && checkedOutCmsUser.Id == userToCheck.Id;
        }
    }
}
