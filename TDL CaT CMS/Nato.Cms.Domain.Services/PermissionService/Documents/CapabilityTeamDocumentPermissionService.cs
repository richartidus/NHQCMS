using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Extensions;

namespace Nato.Cms.Domain.Services.PermissionService.Documents
{
    /// <summary>
    /// Service to check the permissions between a user and capability team document.
    /// </summary>
    public class CapabilityTeamDocumentPermissionService : BaseDocumentPermissionService
    {
        /// <summary>
        /// Creates a new service to check the permissions between a user and capability team document.
        /// </summary>
        public CapabilityTeamDocumentPermissionService(IPermissionChecker permissionChecker, SystemUser user)
            : base(permissionChecker, user)
        {
        }

        /// <summary>
        /// Gets the users account for the document.
        /// </summary>
        /// <param name="document">The document to get the group account of.</param>
        /// <returns>Group account for the user this service is for and for the group the document is for.</returns>
        protected override Account GetUserGroupAccountForDocument(Document document)
        {
            return document.SubmittedTo().GetAccountForUser(User.CmsUser);
        }

        protected override bool CanViewDraftOfDocument(Document documentWithDraft)
        {
            return documentWithDraft.UserCanWorkWithDrafts(User.CmsUser)
                   && HasDocumentPermissionFromProperty(documentWithDraft, document => document.ViewDraftPermission);
        }

        /// <summary>
        /// Returns a boolean value as to whether the user can edit a draft document
        /// </summary>
        /// <param name="documentWithDraft">Document to determine permissions for</param>
        /// <returns></returns>
        protected override bool CanEditDraftOfDocument(Document documentWithDraft)
        {
            bool canEdit = documentWithDraft.UserCanWorkWithDrafts(User.CmsUser)
                           &&
                           HasDocumentPermissionFromProperty(
                               documentWithDraft,
                               document => document.CheckOutInDraftPermission);
            return canEdit;
        }
    }
}
