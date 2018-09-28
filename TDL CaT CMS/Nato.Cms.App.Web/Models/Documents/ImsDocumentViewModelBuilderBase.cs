using System;
using System.Linq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Documents.Enums;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Services.DGWM;
using Nato.Cms.Domain.Services.UserService.Exceptions;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Base class which with common logic for IMS document view model
    /// </summary>
    public abstract class ImsDocumentViewModelBuilderBase : DocumentViewModelBuilderBase
    {
        /// <summary>
        /// Gets the document property as an IMS document
        /// </summary>
        private ImsDocument ImsDocument
        {
            get { return Document as ImsDocument; }
        }

        /// <summary>
        /// Gets the view model property as an IMS document view model
        /// </summary>
        private ImsDocumentViewModelBase ImsViewModel
        {
            get { return ViewModel as ImsDocumentViewModelBase; }
        }

        /// <summary>
        /// Adds AC322 view model specific data to the view model
        /// </summary>
        public override void AddConcretePropertiesToViewModel()
        {
            ImsViewModel.ActionOfficers = ImsDocument.ActionOfficers.Select(actionOfficer => actionOfficer.ToString());
            ImsViewModel.ActionType = ImsDocument.ActionType;

            if (ImsDocument.EndOfCommentOrSilence != null)
            {
                ImsViewModel.EndOfCommentOrSilence = ImsDocument.EndOfCommentOrSilence.Value;
            }

            var checkedOutCmsUser = _documentRevisionService.DraftCheckedOutTo(ImsDocument.GetLatestCreatedRevision());
            ImsViewModel.IsCheckedOutToUser = checkedOutCmsUser != null && checkedOutCmsUser.Id == User.Id;

            ImsViewModel.ActionSheetRequired = ImsDocument.ActionSheetRequired;
            ImsViewModel.FrenchTranslationRequired = ImsDocument.FrenchTranslationRequired;
            ImsViewModel.Remarks = ImsDocument.Remarks;
            ImsViewModel.Addressee = ImsDocument.Addressee;
            ImsViewModel.Workflow = UnitOfWork.GetRepository<DgwmWorkflow>()
                .Get(w => w.Document.Id == ImsDocument.Id && w.State != DgwmWorkflowState.Closed)
                .FirstOrDefault();

            if (ImsViewModel.Workflow != null)
            {
                var workflowProcess = new DgwmWorkflowProcess(ImsViewModel.Workflow);
                var currentReviewer = workflowProcess.GetCurrentViewLine();
                if (currentReviewer != null)
                {
                    ImsViewModel.UserReviewing = currentReviewer.Reviewer != null
                        ? UserHelper.GetFullUserName(currentReviewer.Reviewer)
                        : null;
                }
                else
                {
                    ImsViewModel.UserReviewing = null;
                }
            }

            var workflow = UnitOfWork.GetRepository<DgwmWorkflow>()
                .UnderlyingDbSet()
                .SingleOrDefault(dgwm => dgwm.Document.Id == ImsDocument.Id);

            ImsViewModel.CanStartReview = ImsDocumentPermissionService.CanStartReview(ImsDocument, User);

            ImsViewModel.CanManageReview = ImsDocumentPermissionService.CanManageReview(ImsDocument, User);

            ImsViewModel.CanCloseCommentPeriodOrSilenceProcedure = ImsDocument.Draft?.Status != RevisionStatus.ApprovedForComments &&
                ImsDocument.ActionType != ImsDocumentActionType.None &&
                (ImsDocument.ActionOfficers.Contains(User) ||
                ImsDocument.OriginatingUser == User) &&
                ImsDocument.EndOfCommentOrSilence > DateTime.UtcNow;

            if (workflow != null)
            {
                ImsViewModel.IsInReviewSequence = ImsDocumentPermissionService.IsInReviewSequence(workflow, User);
            }

            AddAdditionalConcretePropertiesToViewModel();
        }

        /// <summary>
        /// Returns the document number.
        /// </summary>
        /// <returns>The document number for the <see cref="Document"/>.</returns>
        public override string GetDocumentNumber()
        {
            return ImsDocument.DocumentNumber;
        }

        /// <summary>
        /// Retrieve the <see cref="DocumentOwner"/> for the <see cref="Document"/> the view model is for.
        /// </summary>
        /// <returns>The <see cref="DocumentOwner"/>. for the <see cref="Document"/> the view model is for.</returns>
        protected override DocumentOwner GetDocumentOwner()
        {
            return User.GetUserOwner();
        }

        /// <summary>
        /// Opportunity for inheritors to add additional properties common to that IMS document type
        /// </summary>
        protected abstract void AddAdditionalConcretePropertiesToViewModel();

        /// <summary>
        /// Get draft buttons for a document which is not currently being collaborated on.
        /// </summary>
        /// <param name="draftRevision">The draft revision to get the buttons of.</param>
        /// <returns>Buttons to show if the document is not being collaborated on.</returns>
        protected override DocumentDraftButtons GetDraftNotCollaboratingButtons(Revision draftRevision)
        {
            var buttonsToShow = DocumentDraftButtons.None;

            if (draftRevision.Status == RevisionStatus.ApprovedForComments && ImsDocument.ActionType != ImsDocumentActionType.None)
            {
                if (ImsDocument.EndOfCommentOrSilence > DateTime.UtcNow)
                {
                    buttonsToShow |= DocumentDraftButtons.PublishAnyway;
                }
                else
                {
                    buttonsToShow |= DocumentDraftButtons.Publish;
                }
            }

            return buttonsToShow;
        }

        /// <summary>
        /// Determines whether the user can publish the document
        /// </summary>
        /// <param name="draftRevision">Revision that will be published.</param>
        /// <param name="fileCheckedOut">Whether the file is checked out.</param>
        /// <returns>Result of query</returns>
        protected override bool UserCanPublishDocument(Revision draftRevision, bool fileCheckedOut)
        {
            var documentStatusValid = draftRevision.Status == RevisionStatus.ApprovedForComments && fileCheckedOut == false;
            var userValid = false;
            try
            {
                userValid = User.GetDocumentOwner(Document.Group).Id == draftRevision.Document.Originator.Id;
            }
            catch (GroupAccountNotFoundException)
            {
                userValid = Document.GetUnpublishedRevision().ActiveCollaboration.Collaborators
                    .Any(collaborator => collaborator.User.Id == User.Id);
            }

            return documentStatusValid && userValid;
        }
    }
}
