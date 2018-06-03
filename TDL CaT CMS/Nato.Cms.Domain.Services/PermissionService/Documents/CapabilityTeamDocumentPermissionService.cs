using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;

namespace Nato.Cms.Domain.Services.PermissionService.Documents
{
    /// <summary>
    /// Service to check the permissions between a user and capability team document.
    /// </summary>
    public class CapabilityTeamDocumentPermissionService : BaseDocumentPermissionService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilityTeamDocumentPermissionService"/> class.
        /// </summary>
        /// <param name="permissionChecker">The permission checker service to use for checking permissions.</param>
        /// <param name="revisionService">Revision service for interaction with <see cref="Revision"/> entities.</param>
        /// <param name="user">The user the document permission service is for.</param>
        public CapabilityTeamDocumentPermissionService(IPermissionChecker permissionChecker, IDocumentRevisionService revisionService, User user)
            : base(permissionChecker, revisionService, user)
        {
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
        /// Returns a value indicating whether the <see cref="User"/> can view a draft document.
        /// </summary>
        /// <param name="documentWithDraft">The document with a draft.</param>
        /// <returns>Value indicating whether the <see cref="User"/> can view a draft document.</returns>
        protected override bool CanViewDraftOfDocument(IDocument documentWithDraft)
        {
            return documentWithDraft.UserCanWorkWithDrafts(User)
                   && HasDocumentPermissionFromProperty(documentWithDraft, document => document.ViewDraftPermission);
        }

        /// <summary>
        /// Returns a boolean value as to whether the user can edit a draft document.
        /// </summary>
        /// <param name="documentWithDraft">Document to determine permissions for.</param>
        /// <returns>Boolean value as to whether the user can edit a draft document.</returns>
        protected override bool CanEditDraftOfDocument(IDocument documentWithDraft)
        {
            bool canEdit = documentWithDraft.UserCanWorkWithDrafts(User)
                           &&
                           HasDocumentPermissionFromProperty(
                               documentWithDraft,
                               document => document.CheckOutInDraftPermission);
            return canEdit;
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
