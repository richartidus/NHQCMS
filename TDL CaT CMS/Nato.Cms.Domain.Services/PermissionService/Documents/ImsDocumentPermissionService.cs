using System.Linq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DGWM;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.DGWMWorkflow;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Models.Domain.Extensions;

namespace Nato.Cms.Domain.Services.PermissionService.Documents
{
    /// <summary>
    /// Service to check permissions for IMS documents.
    /// </summary>
    public class ImsDocumentPermissionService : BaseDocumentPermissionService
    {
        private UnitOfWork m_unitOfWork;

        /// <summary>
        /// Checks permissions for IMS documents.
        /// </summary>
        /// <param name="permissionChecker">Permission checker service to use.</param>
        /// <param name="user">The user interacting with the document.</param>
        public ImsDocumentPermissionService(
            UnitOfWork unitOfWork,
            IPermissionChecker permissionChecker,
            SystemUser user)
            : base(permissionChecker, user)
        {
            m_unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Gets the users manager account to check for permissions against.
        /// </summary>
        /// <param name="document">Not used.</param>
        /// <returns>Manager Group account for the user this service is for.</returns>
        protected override Account GetUserGroupAccountForDocument(Document document)
        {
            if (!User.CmsUser.IsNatoHqStaff())
            {
                throw new GroupAccountNotFoundException("User is not NATO HQ staff.");
            }

            // User needs at least 1 group account with group manager role to be able to check permissions against.
            var groupsWithGroupManagerRole = User.CmsUser.GetGroupsWithRole(Role.GroupManager).ToList();
            if (!groupsWithGroupManagerRole.Any())
            {
                throw new GroupAccountNotFoundException("User is not a group manager in any group.");
            }

            return groupsWithGroupManagerRole.First().GetAccountForUser(User.CmsUser);
        }

        protected override bool CanViewDraftOfDocument(Document documentWithDraft)
        {
            var canViewDraft = false;

            if (DocumentUnderReview(documentWithDraft))
            {
                var workflowProcess = GetActiveWorkflowProcessForDocument(documentWithDraft);
                canViewDraft = workflowProcess.Workflow.ReviewerLines.Any(l => l.ReviewerId == User.CmsUser.Id) ||
                               UserIsIniHub();
            }
            else
            {
                canViewDraft = documentWithDraft.UserCanWorkWithDrafts(User.CmsUser)
                               &&
                               HasDocumentPermissionFromProperty(
                                   documentWithDraft,
                                   document => document.ViewDraftPermission);
            }

            return canViewDraft;
        }

        private bool DocumentUnderReview(Document document)
        {
            var workflowProcess = GetActiveWorkflowProcessForDocument(document);
            return workflowProcess != null;
        }

        /// <summary>
        /// Returns a workflow process for a document, if it exists
        /// </summary>
        /// <param name="documentWithDocument">Document to retrieve workfow process for</param>
        /// <returns></returns>
        private DgwmWorkflowProcess GetActiveWorkflowProcessForDocument(Document documentWithDocument)
        {
            var process = default(DgwmWorkflowProcess);
            var workflow = m_unitOfWork.GetRepository<DgwmWorkflow>()
                .Get(w => w.Document.Id == documentWithDocument.Id && w.State != DgwmWorkflowState.Closed)
                .FirstOrDefault();

            if (workflow != null)
            {
                process = new DgwmWorkflowProcess(workflow);
            }

            return process;
        }

        /// <summary>
        /// Boolean value as to whether a user can edit a draft Ims Document
        /// </summary>
        /// <param name="documentWithDraft">Document to determine permission for</param>
        /// <returns>Boolean value as to whether a user can edit the draft Ims Document provided</returns>
        protected override bool CanEditDraftOfDocument(Document documentWithDraft)
        {
            var canEdit = false;
            if (DocumentUnderReview(documentWithDraft))
            {
                var workflowProcess = GetActiveWorkflowProcessForDocument(documentWithDraft);
                if (workflowProcess.Workflow.State != DgwmWorkflowState.iHubPublishing)
                {
                    var currentReviewLine = workflowProcess.GetCurrentViewLine();
                    if (currentReviewLine != null)
                    {
                        var currentReviewer = currentReviewLine.Reviewer;
                        canEdit = currentReviewer.Equals(User.CmsUser);
                    }
                }
                else
                {
                    canEdit = UserIsIniHub();
                }
            }
            else
            {
                var document = documentWithDraft as ImsDocument;
                canEdit = document.OriginatingUser.Equals(User.CmsUser);
            }

            return canEdit;
        }

        /// <summary>
        /// Return a boolean value as to whether the current user is within the iHubPublishing roles
        /// </summary>
        /// <returns>Boolean value as to whether the current user is within the iHubPublishing roles</returns>
        private bool UserIsIniHub()
        {
            var users = m_unitOfWork.GetRepository<CmsGlobalRole>()
                .Get(m => m.Role == GlobalRole.iHubPublishing)
                .Select(r => m_unitOfWork.GetRepository<User>().Get(r.UserId.Value));
            return users.Any(m => m.Id == User.CmsUser.Id);
        }
    }
}
