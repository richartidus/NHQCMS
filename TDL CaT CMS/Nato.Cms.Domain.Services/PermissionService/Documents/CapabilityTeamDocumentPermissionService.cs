using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;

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
            : base(permissionChecker, user) { }

        /// <summary>
        /// Gets the users account for the document.
        /// </summary>
        /// <param name="document">The document to get the group account of.</param>
        /// <returns>Group account for the user this service is for and for the group the document is for.</returns>
        protected override Account GetUserGroupAccountForDocument(Document document)
        {
            return User.GetAccountForGroup(document.SubmittedTo());
        }

        protected override bool CanViewDraftOfDocument(Document documentWithDraft)
        {
            return documentWithDraft.UserCanWorkWithDrafts(User.CmsUser)
                    && HasDocumentPermissionFromProperty(documentWithDraft, document => document.ViewDraftPermission);
        }
    }
}
