using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;

namespace Nato.Cms.Domain.Services.PermissionService.Documents
{
    /// <summary>
    /// <see cref="GeneralDocument"/> service for interaction with <see cref="GeneralDocument"/>.
    /// </summary>
    public class GeneralDocumentPermissionService : BaseDocumentPermissionService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralDocumentPermissionService"/> class.
        /// </summary>
        /// <param name="permissionChecker">Permission checker </param>
        /// <param name="revisionService">Revision service for interaction with <see cref="Revision"/>.</param>
        /// <param name="user">User attempting to check for permission.</param>
        public GeneralDocumentPermissionService(IPermissionChecker permissionChecker, IDocumentRevisionService revisionService, User user)
            : base(permissionChecker, revisionService, user)
        {
        }

        /// <summary>
        /// Returns a boolean value as to whether the user can edit a draft document.
        /// </summary>
        /// <param name="documentWithDraft">Document to determine permissions for.</param>
        /// <returns>Boolean value indicating whether the user can edit a draft document.</returns>
        protected override bool CanEditDraftOfDocument(IDocument documentWithDraft)
        {
            return documentWithDraft.UserCanWorkWithDrafts(User)
                && HasDocumentPermissionFromProperty(
                    documentWithDraft,
                    document => document.CheckOutInDraftPermission);
        }

        /// <summary>
        /// Returns a boolean value as to whether the <see cref="User"/> can view the draft
        /// <see cref="Revision"/> of a <see cref="GeneralDocument"/>.
        /// </summary>
        /// <param name="documentWithDraft">Document to determine permission for.</param>
        /// <returns>
        /// Boolean value as to whether the <see cref="User"/> can view the draft
        /// <see cref="Revision"/> of a <see cref="GeneralDocument"/>.
        /// </returns>
        protected override bool CanViewDraftOfDocument(IDocument documentWithDraft)
        {
            return documentWithDraft.UserCanWorkWithDrafts(User)
                && HasDocumentPermissionFromProperty(documentWithDraft, document => document.ViewDraftPermission);
        }

        /// <summary>
        /// Gets the users account for the document.
        /// </summary>
        /// <param name="document">The document to get the group account of.</param>
        /// <returns>Group account for the user this service is for and for the group the document is for.</returns>
        protected override Account GetUserGroupAccountForDocument(IDocument document)
        {
            return document.Group.GetAccount(User);
        }

        /// <summary>
        /// Return the <see cref="DocumentOwner"/> for the <see cref="Document"/> being
        /// checked for permissions.
        /// </summary>
        /// <param name="document">Document being checked for permissions.</param>
        /// <returns>The <see cref="DocumentOwner"/> for the <see cref="Document"/>.</returns>
        protected override DocumentOwner GetDocumentOwner(IDocument document)
        {
            return User.GetDocumentOwner(document.Group);
        }
    }
}
