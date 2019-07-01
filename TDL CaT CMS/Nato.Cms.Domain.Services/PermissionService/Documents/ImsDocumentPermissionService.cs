using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DGWM;
using Nato.Cms.Domain.Services.DocumentService.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.UserService.Exceptions;

namespace Nato.Cms.Domain.Services.PermissionService.Documents
{
    /// <summary>
    /// Service to check permissions for IMS documents.
    /// </summary>
    public class ImsDocumentPermissionService : BaseDocumentPermissionService
    {
        private UnitOfWork m_unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentPermissionService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="permissionChecker">Permission checker service to use.</param>
        /// <param name="revisionService">Service for </param>
        /// <param name="user">The user interacting with the document.</param>
        public ImsDocumentPermissionService(
            UnitOfWork unitOfWork,
            IPermissionChecker permissionChecker,
            IDocumentRevisionService revisionService,
            User user)
            : base(permissionChecker, revisionService, user)
        {
            m_unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Method for checking to see if the given user has permission to start reviews.
        /// </summary>
        /// <param name="imsDocument">The document to check the permissions for.</param>
        /// <param name="user">The current user to check the permissions for.</param>
        /// <returns>True or false.</returns>
        public bool CanStartReview(ImsDocument imsDocument, User user)
        {
            var checkedOutUser = RevisionService.DraftCheckedOutTo(imsDocument.GetLatestCreatedRevision());

            return (imsDocument.IsOriginator(user) || imsDocument.IsActionOfficer(user)) &&
                checkedOutUser == null &&
                imsDocument.Revisions.First().Status != RevisionStatus.UnderCollaboration &&
                imsDocument.Revisions.First().Status != RevisionStatus.ApprovedForComments;
        }

        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> has permission to close the Comment Period / Silence Procedure of the given <see cref="ImsDocument"/>.
        /// </summary>
        /// <param name="imsDocument">The document to check against.</param>
        /// <param name="user">The user to check.</param>
        /// <returns>True if user has permission.</returns>
        /// <remarks>
        /// Rules to validate:
        /// 1. Document is not approved for comments
        /// 2. Document is under a Comment Period / Silence Procedure
        /// 3. User is Action Officer or Originator
        /// 4. The Comment Period / Silence Procedure hasn't passed its end date
        /// 5. Silence not broken
        /// </remarks>
        public bool CanCloseCommentPeriodOrSilenceProcedure(ImsDocument imsDocument, User user)
        {
            var rulesToValidate = new List<bool>()
            {
                imsDocument.ActionType != ImsDocumentActionType.None,
                (imsDocument.IsActionOfficer(user) ||
                imsDocument.IsOriginator(user)),
                imsDocument.EndOfCommentOrSilence > DateTimeOffset.UtcNow,
                imsDocument.SilenceBroken == false
            };

            return rulesToValidate.TrueForAll(rule => rule);
        }

        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> has permission to break silence on the given <see cref="ImsDocument"/>.
        /// </summary>
        /// <param name="imsDocument">The document to check.</param>
        /// <param name="user">The user to check permissions for.</param>
        /// <returns>True if the user can break the silence.</returns>
        public bool CanBreakSilence(ImsDocument imsDocument, User user)
        {
            var rulesToValidate = new List<bool>()
            {
                imsDocument.ActionType != ImsDocumentActionType.None,
                (imsDocument.IsActionOfficer(user) ||
                imsDocument.IsOriginator(user)),
                imsDocument.EndOfCommentOrSilence > DateTimeOffset.UtcNow,
                imsDocument.SilenceBroken == false
            };

            return rulesToValidate.TrueForAll(rule => rule);
        }

        /// <summary>
        /// Method for checking to see if the given user has permission to manage reviews.
        /// </summary>
        /// <param name="imsDocument">The document to check the permissions for.</param>
        /// <param name="user">The current user to check the permissions for.</param>
        /// <returns>True or false.</returns>
        public bool CanManageReview(ImsDocument imsDocument, User user)
        {
            var checkedOutUser = RevisionService.DraftCheckedOutTo(imsDocument.GetLatestCreatedRevision());
            var currentReviewer = default(User);
            var documentWorkflow = m_unitOfWork.GetRepository<DgwmWorkflow>().Get()
                .SingleOrDefault(workflow => workflow.Document.Id == imsDocument.Id);
            if (documentWorkflow != null &&
                documentWorkflow.State == DgwmWorkflowState.UnderReview)
            {
                currentReviewer = documentWorkflow.GetReviewingReviewLine()?.Reviewer;
            }

            return ((imsDocument.IsOriginator(user) ||
                imsDocument.IsActionOfficer(user) ||
                currentReviewer?.Id == user.Id) &&
                checkedOutUser == null &&
                imsDocument.Revisions.First().Status == RevisionStatus.UnderReview);
        }

        /// <summary>
        /// Method for checking to see if the given user is in the review process.
        /// </summary>
        /// <param name="workflow">The workflow to check the permissions for.</param>
        /// <param name="user">The current user to check the permissions for.</param>
        /// <returns>True or false.</returns>
        public bool IsInReviewSequence(DgwmWorkflow workflow, User user)
        {
            return workflow.ReviewerLines.Select(line => line.Reviewer).Contains(user);
        }

        /// <summary>
        /// Gets the users manager account to check for permissions against.
        /// </summary>
        /// <param name="document">Not used.</param>
        /// <returns>Manager Group account for the user this service is for.</returns>
        protected override Account GetUserGroupAccountForDocument(IDocument document)
        {
            throw new NotImplementedException();
        }

        protected override bool CanViewDraftOfDocument(IDocument documentWithDraft)
        {
            var canViewDraft = false;

            if (DocumentUnderReview(documentWithDraft))
            {
                var workflowProcess = GetActiveWorkflowProcessForDocument(documentWithDraft);
                canViewDraft = workflowProcess.Workflow.ReviewerLines.Any(l => l.Reviewer?.Id == User.Id) ||
                               UserIsIniHub();
            }
            else
            {
                canViewDraft = documentWithDraft.UserCanWorkWithDrafts(User)
                               &&
                               HasDocumentPermissionFromProperty(
                                   documentWithDraft,
                                   document => document.ViewDraftPermission);
            }

            return canViewDraft;
        }

        private bool DocumentUnderReview(IDocument document)
        {
            var workflowProcess = GetActiveWorkflowProcessForDocument(document);
            return workflowProcess != null;
        }

        /// <summary>
        /// Returns a workflow process for a document, if it exists
        /// </summary>
        /// <param name="documentWithDocument">Document to retrieve workfow process for</param>
        /// <returns></returns>
        private DgwmWorkflowProcess GetActiveWorkflowProcessForDocument(IDocument documentWithDocument)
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
        protected override bool CanEditDraftOfDocument(IDocument documentWithDraft)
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
                        canEdit = currentReviewer.Equals(User);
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
                canEdit = document.OriginatingUser.Equals(User) && User.IsNatoSupportStaff();
            }

            return canEdit;
        }

        /// <summary>
        /// Validates whether the current user can edit metadata for a document.
        /// </summary>
        /// <param name="document">Document to validate whether the current user has permission to edit metadata for.</param>
        /// <returns>Boolean value as to whether the current user can edit metadata.</returns>
        /// <remarks>
        /// Rules are:
        /// 1) User must be of the same Originator Participating entity.
        /// 2) Document must have a revision that is in draft.
        /// 3) Revision must be checked in.
        /// </remarks>
        public override bool CanEditMetadata(IDocument document)
        {
            var canEditMetadata = false;

            try
            {
                var rulesToValidate = new List<bool>()
                {
                    GetDocumentOwner(document).Id == document.Originator.Id,
                    document.HasDraft && RevisionService.DraftExists(document.Draft),
                    document.HasDraft && RevisionService.DraftCheckedOut(document.Draft) == false,
                    CanEditDraft(document)
                };

                canEditMetadata = rulesToValidate.TrueForAll(rule => rule);
            }
            catch (GroupAccountNotFoundException)
            {
                canEditMetadata = false;
            }

            return canEditMetadata;
        }

        /// <summary>
        /// Checks if a user has the correct permissions and/or participating entity to view a documents metadata.
        /// </summary>
        /// <param name="documentBeingViewed">The document that is attempting to be viewed by the user.</param>
        /// <returns>True if the user the service is for can view document metadata, false otherwise.</returns>
        public override bool CanViewDocumentMetadata(IDocument documentBeingViewed)
        {
            var canViewDocumentData = false;

            if (documentBeingViewed.OnlyContainsDrafts && CanViewDraft(documentBeingViewed))
            {
                canViewDocumentData = true;
            }
            else if (!documentBeingViewed.OnlyContainsDrafts)
            {
                canViewDocumentData = true;
            }

            return canViewDocumentData;
        }

        /// <summary>
        /// Return the <see cref="DocumentOwner"/> for the <see cref="Document"/> being
        /// checked for permissions.
        /// </summary>
        /// <param name="document">Document being checked for permissions.</param>
        /// <returns>The <see cref="DocumentOwner"/> for the <see cref="Document"/>.</returns>
        protected override DocumentOwner GetDocumentOwner(IDocument document)
        {
            return User.GetUserOwner();
        }

        /// <summary>
        /// Return a boolean value as to whether the current user is within the iHubPublishing roles
        /// </summary>
        /// <returns>Boolean value as to whether the current user is within the iHubPublishing roles</returns>
        private bool UserIsIniHub()
        {
            var users = m_unitOfWork.GetRepository<Nhqc3sGlobalRole>()
                .Get(m => m.Role == GlobalRole.iHubPublishing)
                .Select(r => m_unitOfWork.GetRepository<User>().Get(r.UserId.Value));
            return users.Any(m => m.Id == User.Id);
        }
    }
}
