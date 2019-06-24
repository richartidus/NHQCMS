using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Builders.Collaborations;
using Nato.Cms.App.Web.Models.Collaborations;
using Nato.Cms.App.Web.Models.Documents.Enums;
using Nato.Cms.App.Web.Models.Documents.Exceptions;
using Nato.Cms.App.Web.Models.Editors.Collaborators;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Documents;
using Nato.Cms.Domain.Services.UserService.Exceptions;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Base class from which implementors of the <see cref="IDocumentViewModelBuilder"/>
    /// </summary>
    public abstract class DocumentViewModelBuilderBase : IDocumentViewModelBuilder
    {
        /// <summary>
        /// Service for interaction with the IMS document service.
        /// </summary>
        protected IImsDocumentService _imsDocumentService;

        /// <summary>
        /// Document revision service.
        /// </summary>
        protected IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Service to use when checking if a user has permissions on a document.
        /// </summary>
        private IDocumentPermissionService _documentPermissionService;

        /// <summary>
        /// Service to use when a document has a collaboration associated to it.
        /// </summary>
        private IDocumentCollaborationService _collaborationService;

        /// <summary>
        /// Latest revision for the document or draft revision if there is no published revision.
        /// </summary>
        private Revision _latestRevision;

        /// <summary>
        /// Builder for building a <see cref="CollaborationHistoryItemViewModel"/>.
        /// </summary>
        private CollaborationHistoryItemViewModelBuilder _collaborationHistoryItemViewModelBuilder;

        /// <summary>
        /// Gets the name of the view that is to be used with document view model
        /// </summary>
        public abstract string ViewName { get; }

        /// <summary>
        /// Gets the unit of work for interaction with the database.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; private set; }

        /// <summary>
        /// Gets the user that is interacting with the document.
        /// </summary>
        protected User User { get; private set; }

        /// <summary>
        /// Gets the view model that is being constructed.
        /// </summary>
        protected DocumentViewModel ViewModel { get; private set; }

        /// <summary>
        /// Gets the document that is used to construct the document.
        /// </summary>
        protected Document Document { get; private set; }

        /// <summary>
        /// Gets the service for interaction with document permissions.
        /// </summary>
        protected ImsDocumentPermissionService ImsDocumentPermissionService { get; private set; }

        /// <summary>Construct the view model.</summary>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        /// <param name="collaborationService">Service for collaboration on <see cref="Document"/> entities.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        /// <param name="imsDocumentPermissionService">Service for interaction with document permissions.</param>
        /// <param name="document">Document that the view model will represent.</param>
        /// <param name="user">User retrieving the view.</param>
        /// <param name="unitOfWork">The unit of work for interacting with the database.</param>
        /// <returns>Constructed view model.</returns>
        public DocumentViewModel Build(
            IDocumentRevisionService documentRevisionService,
            IDocumentCollaborationService collaborationService,
            IImsDocumentService imsDocumentService,
            ImsDocumentPermissionService imsDocumentPermissionService,
            Document document,
            User user,
            UnitOfWork unitOfWork)
        {
            _documentRevisionService = documentRevisionService
                ?? throw new ArgumentNullException($"{nameof(documentRevisionService)} cannot be null.");
            _collaborationService = collaborationService
                ?? throw new ArgumentNullException($"{nameof(collaborationService)} cannot be null.");
            _imsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException($"{nameof(imsDocumentService)} cannot be null.");
            ImsDocumentPermissionService = imsDocumentPermissionService
                ?? throw new ArgumentNullException($"{nameof(imsDocumentPermissionService)} cannot be null.");

            _collaborationHistoryItemViewModelBuilder = new CollaborationHistoryItemViewModelBuilder(collaborationService);

            Document = document;
            User = user;
            UnitOfWork = unitOfWork
                ?? throw new ArgumentNullException($"{nameof(unitOfWork)} cannot be null.");
            ViewModel = ConstructViewModel();

            var permissionChecker = new PermissionChecker(
                unitOfWork.GetRepository<GlobalPermission>(),
                unitOfWork.GetRepository<AccountPermission>());

            var documentPermissionFactory = new DocumentPermissionServiceFactory(
                UnitOfWork,
                permissionChecker,
                _documentRevisionService);
            _documentPermissionService = documentPermissionFactory.GetServiceForDocument(Document, User);

            _latestRevision = Document.GetUnpublishedRevision() ?? Document.GetLatestPublishedRevision();
            if (_latestRevision == null)
            {
                throw new NoRevisionsException("Document contains no published or draft revisions.");
            }

            AddUserInformationToViewModel();
            AddGenericPropertiesToViewModel();
            AddConcretePropertiesToViewModel();
            return ViewModel;
        }

        /// <summary>
        /// Constructs the view model.
        /// </summary>
        /// <returns>The view model constructed.</returns>
        public abstract DocumentViewModel ConstructViewModel();

        /// <summary>
        /// Add properties specific to implementation of the view model
        /// </summary>
        public abstract void AddConcretePropertiesToViewModel();

        /// <summary>
        /// Retrieve the number for the <see cref="Domain.Models.Document"/> the view model is for.
        /// </summary>
        /// <returns>The number for the <see cref="Domain.Models.Document"/> the view model is for.</returns>
        public abstract string GetDocumentNumber();

        /// <summary>
        /// Retrieve the <see cref="DocumentOwner"/> for the <see cref="Domain.Models.Document"/> the view model is for.
        /// </summary>
        /// <returns>The <see cref="DocumentOwner"/>. for the <see cref="Domain.Models.Document"/> the view model is for.</returns>
        protected abstract DocumentOwner GetDocumentOwner();

        /// <summary>
        /// Get draft buttons for a document which is not currently being collaborated on.
        /// </summary>
        /// <param name="draftRevision">The draft revision to get the buttons of.</param>
        /// <returns>Buttons to show if the document is not being collaborated on.</returns>
        protected virtual DocumentDraftButtons GetDraftNotCollaboratingButtons(Revision draftRevision)
        {
            var buttonsToShow = DocumentDraftButtons.None;

            if (UserCanPublishDocument(draftRevision, SharePointDraftIsCheckedOut()))
            {
                buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.Publish);
            }
            else
            {
                buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.RequestPublish);
            }

            return buttonsToShow;
        }

        /// <summary>
        /// Determines whether the user can publish the document
        /// </summary>
        /// <param name="draftRevision">Revision that will be </param>
        /// <param name="fileCheckedOut">Whether the file is checked out.</param>
        /// <returns>Result of query</returns>
        protected virtual bool UserCanPublishDocument(Revision draftRevision, bool fileCheckedOut)
        {
            draftRevision.EnsureNotNull(nameof(draftRevision));
            var documentStatusValid = draftRevision.Status == RevisionStatus.Draft && fileCheckedOut == false;
            var userValid = false;
            try
            {
                // True if the user is of the same DocumentOwner and if the user meets the required permission.
                userValid = User.GetDocumentOwner(Document.Group).Id == draftRevision.Document.Originator.Id
                            &&
                            _documentPermissionService.HasDocumentPermission(
                                Document,
                                draftRevision.Document.PublishRejectPermission);
            }
            catch (GroupAccountNotFoundException)
            {
                // True if the user is one of the collaborators.
                userValid = Document.GetUnpublishedRevision().ActiveCollaboration.Collaborators
                    .Any(collaborator => collaborator.User.Id == User.Id);
            }
            catch (NotSupportedException)
            {
            }

            return documentStatusValid && userValid;
        }

        /// <summary>
        /// Method for adding generic properties to the view model.
        /// </summary>
        private void AddGenericPropertiesToViewModel()
        {
            ViewModel.Id = Document.Id;
            ViewModel.Title = Document.Title;
            ViewModel.DocumentNumber = GetDocumentNumber();
            ViewModel.CollaborationHistoryViewModel = GetCollaborationHistoryViewModel();
            ViewModel.SecurityClassification = _latestRevision.Classification.Name;
            ViewModel.Releasability = _latestRevision.Releasability.DisplayName;
            AddPublishedRevisionsToViewModel();
            AddDraftsToViewModel();
        }

        /// <summary>
        /// Method for adding drafts to the view model.
        /// </summary>
        private void AddDraftsToViewModel()
        {
            var draftRevision = Document.GetUnpublishedRevision();
            if (draftRevision == null || !_documentPermissionService.CanViewDraft(Document))
            {
                return;
            }

            var draftViewModel = new DocumentsDraftViewModel
            {
                DocumentId = Document.Id,
                RevisionId = draftRevision.Id,
                DocumentNumber = draftRevision.DocumentNumber,
                RevisionStatus = draftRevision.Status,
                UserCanStartCollaborationOnDocument = Document.CanStartCollaborationOnDocument(User),
                UserHasPermissionToStartOrCancelCollaborationOnDocument =
                    Document.CanStartCollaborationOnDocument(User),
                DraftButtons = GetDraftButtons(),
                SharePointFileExists = SharePointDraftExists()
            };

            AddCollaboratorDataToViewModel(draftRevision, draftViewModel);

            if (SharePointDraftExists())
            {
                draftViewModel.CheckedOut = SharePointDraftIsCheckedOut();
            }

            if (SharePointDraftExists() && SharePointDraftIsCheckedOut())
            {
                var checkedOutUser = _documentRevisionService.DraftCheckedOutTo(Document.GetUnpublishedRevision());
                draftViewModel.CheckedOutToCmsId = checkedOutUser.Id;
                draftViewModel.CheckedOutTo = checkedOutUser.FullName;
            }

            draftViewModel.UserCanPublishDocument = UserCanPublishDocument(draftRevision, draftViewModel.CheckedOut);

            ViewModel.Draft = draftViewModel;
        }

        /// <summary>
        /// Gets the buttons to show in the draft partial.
        /// </summary>
        /// <returns>Flag enum containing all draft buttons that need to be shown to the user.</returns>
        private DocumentDraftButtons GetDraftButtons()
        {
            var buttonsToShow = DocumentDraftButtons.None;

            if (_documentPermissionService.CanEditDraft(Document) && !SharePointDraftExists())
            {
                buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.CheckIn);
            }
            else if (_documentPermissionService.CanEditDraft(Document) && SharePointDraftExists() &&
                     !SharePointDraftIsCheckedOut())
            {
                buttonsToShow |= GetDraftCheckedInButtons();
            }
            else if (_documentPermissionService.CanEditDraft(Document) && DraftIsCheckedOutToViewingUser())
            {
                buttonsToShow |= GetDraftIsCheckedOutToViewingUserButtons();
            }
            else
            {
                buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.View);
            }

            var draftRevision = Document.GetUnpublishedRevision();
            if (draftRevision.Status == RevisionStatus.UnderCollaboration)
            {
                var collaboration = draftRevision.ActiveCollaboration;
                bool isOriginator = _collaborationService.IsOriginator(collaboration, User);

                if (isOriginator && collaboration.AwaitingOriginatorAcknowledgement)
                {
                    buttonsToShow |= DocumentDraftButtons.AcknowledgeExtendCollaboration;
                }
            }

            if (_documentPermissionService.CanDeleteDraft(Document) && !SharePointDraftIsCheckedOut())
            {
                // Hide delete draft if under active collaboration or active review.
                if (draftRevision.Status.IsDeletable())
                {
                    if (draftRevision.Status.InApproval())
                    {
                        if (User.GetRoleInGroup(Document.Group) == AccountRole.HeadOfDelegation)
                        {
                            buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.Delete);
                        }
                    }
                    else
                    {
                        buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.Delete);
                    }
                }
            }

            return buttonsToShow;
        }

        /// <summary>
        /// Gets the draft buttons to show if a draft is checked in.
        /// </summary>
        /// <returns>Buttons to show if draft is checked in.</returns>
        private DocumentDraftButtons GetDraftCheckedInButtons()
        {
            var buttonsToShow = GetButtonIfUserHasPermission(DocumentDraftButtons.View);

            var draftRevision = Document.GetUnpublishedRevision();
            if (draftRevision.Status != RevisionStatus.ApprovalPending)
            {
                buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.CheckOut);

                // Checked in AC/322 documents have an option to change the header logo if they have one.
                var ac322Document = Document as Ac322Document;
                if (ac322Document?.HeaderLogo != null)
                {
                    buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.ChangeHeaderLogo);
                }

                buttonsToShow |= GetDraftCollaborationButtons(draftRevision);
            }
            else if (draftRevision.Status == RevisionStatus.ApprovalPending &&
                     User.GetRoleInGroup(_latestRevision.Document.Group) == AccountRole.HeadOfDelegation)
            {
                buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.Publish);
                if (!(Document is ImsDocument))
                {
                    buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.Reject);
                }
            }

            return buttonsToShow;
        }

        /// <summary>
        /// Gets the draft buttons to show if a draft is being collaborated on.
        /// </summary>
        /// <param name="draftRevision">The draft revision to get the buttons for.</param>
        /// <returns>Buttons to show if a document is being collaborated on.</returns>
        private DocumentDraftButtons GetDraftCollaborationButtons(Revision draftRevision)
        {
            var buttonsToShow = default(DocumentDraftButtons);

            if (draftRevision.Status != RevisionStatus.UnderCollaboration)
            {
                buttonsToShow |= GetDraftNotCollaboratingButtons(draftRevision);
            }

            if (draftRevision.Status == RevisionStatus.UnderCollaboration)
            {
                var collaboration = draftRevision.ActiveCollaboration;
                bool isOriginator = _collaborationService.IsOriginator(collaboration, User);

                if (isOriginator)
                {
                    buttonsToShow |= DocumentDraftButtons.AddCollaborators;
                }
            }

            if (draftRevision.Status == RevisionStatus.Draft && Document.CanStartCollaborationOnDocument(User))
            {
                buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.StartCollaboration);
            }

            return buttonsToShow;
        }

        /// <summary>
        /// Gets the draft buttons to show if a document is checked out to the user viewing the document.
        /// </summary>
        /// <returns>Buttons to show if the draft is checked out to the current user.</returns>
        private DocumentDraftButtons GetDraftIsCheckedOutToViewingUserButtons()
        {
            var buttonsToShow = DocumentDraftButtons.None;

            buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.Edit);
            buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.CheckIn);
            buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.DiscardCheckOut);

            return buttonsToShow;
        }

        /// <summary>
        /// Gets the permission required to use a specific draft button.
        /// </summary>
        /// <param name="button">The button to get the permission of.</param>
        /// <returns>Permission required to use a button.</returns>
        private Permission GetPermissionForButton(DocumentDraftButtons button)
        {
            var buttonPermission = default(Permission);

            switch (button)
            {
                case DocumentDraftButtons.CheckIn:
                case DocumentDraftButtons.CheckOut:
                case DocumentDraftButtons.DiscardCheckOut:
                case DocumentDraftButtons.Edit:
                case DocumentDraftButtons.StartCollaboration:
                case DocumentDraftButtons.ChangeHeaderLogo:
                    buttonPermission = Document.CheckOutInDraftPermission;
                    break;
                case DocumentDraftButtons.Publish:
                case DocumentDraftButtons.Reject:
                    buttonPermission = Document.PublishRejectPermission;
                    break;
                case DocumentDraftButtons.RequestPublish:
                    buttonPermission = Document.RequestPublishPermission;
                    break;
                case DocumentDraftButtons.View:
                    buttonPermission = Document.ViewDraftPermission;
                    break;
                case DocumentDraftButtons.Delete:
                    buttonPermission = Document.CheckOutInDraftPermission;
                    break;
                default:
                    throw new ArgumentException("Draft button permission not implemented.");
            }

            return buttonPermission;
        }

        /// <summary>
        /// Gets the collaboration right required to use a specific draft button.
        /// </summary>
        /// <param name="button">The button to get the collaboration rights of.</param>
        /// <returns>Collaboration right required to use a button.</returns>
        private CollaborationRight GetCollaboratorRightForButton(DocumentDraftButtons button)
        {
            var buttonCollaborationRight = CollaborationRight.Read;

            switch (button)
            {
                case DocumentDraftButtons.CheckIn:
                case DocumentDraftButtons.CheckOut:
                case DocumentDraftButtons.DiscardCheckOut:
                case DocumentDraftButtons.Edit:
                    buttonCollaborationRight = CollaborationRight.ReadWrite;
                    break;
                case DocumentDraftButtons.View:
                    buttonCollaborationRight = CollaborationRight.Read;
                    break;
                default:
                    throw new ArgumentException(
                        "Draft button permission not implemented for collaboration rights check.");
            }

            return buttonCollaborationRight;
        }

        /// <summary>
        /// Returns the button if the user the builder is for has permission to use the button.
        /// </summary>
        /// <param name="button">The button the user needs permission to use.</param>
        /// <returns>The button if the user has permission, the None button otherwise.</returns>
        private DocumentDraftButtons GetButtonIfUserHasPermission(DocumentDraftButtons button)
        {
            var buttonBeingChecked = DocumentDraftButtons.None;

            try
            {
                if (_documentPermissionService.HasDocumentPermission(Document, GetPermissionForButton(button)))
                {
                    buttonBeingChecked = button;
                }
            }
            catch (GroupAccountNotFoundException)
            {
                if (Document.GetUnpublishedRevision().ActiveCollaboration != null)
                {
                    var usersCollaborationRight = Document.GetUnpublishedRevision().ActiveCollaboration.Collaborators
                        .First(collaborator => collaborator.User.Id == User.Id).CollaborationRight;
                    var requiredCollaborationPermission = GetCollaboratorRightForButton(button);

                    if (usersCollaborationRight == requiredCollaborationPermission ||
                        (usersCollaborationRight == CollaborationRight.ReadWrite &&
                         requiredCollaborationPermission == CollaborationRight.Read))
                    {
                        buttonBeingChecked = button;
                    }
                }
            }
            catch (NotSupportedException)
            {
            }

            return buttonBeingChecked;
        }

        /// <summary>
        /// Check whether or not the user the builder is for has the checkout on the draft document.
        /// </summary>
        /// <returns>True if the draft document is checked out to the user, false otherwise.</returns>
        private bool DraftIsCheckedOutToViewingUser()
        {
            var viewingUserHasCheckout = false;

            var userCheckedOutTo = _documentRevisionService.DraftCheckedOutTo(Document.GetUnpublishedRevision());
            if (userCheckedOutTo != null)
            {
                viewingUserHasCheckout = userCheckedOutTo.Id == User.Id;
            }

            return viewingUserHasCheckout;
        }

        /// <summary>
        /// Checks if the SharePoint draft file is checked out.
        /// </summary>
        /// <returns>True if the draft is checked out, false if it is not or if a SharePoint draft doesn't exist.</returns>
        private bool SharePointDraftIsCheckedOut()
        {
            return _documentRevisionService.DraftCheckedOut(Document.GetUnpublishedRevision());
        }

        /// <summary>
        /// Checks if the draft revision for the document exists in SharePoint.
        /// </summary>
        /// <returns>True if the file exists in SharePoint, false otherwise.</returns>
        private bool SharePointDraftExists()
        {
            return _documentRevisionService.DraftExists(Document.GetUnpublishedRevision());
        }

        /// <summary>
        /// Method for adding collaborator data to the view model.
        /// </summary>
        /// <param name="draftRevision">The draft revision to get the coollaborator details from.</param>
        /// <param name="draftViewModel">The draft view model to add the collaborator data to.</param>
        private void AddCollaboratorDataToViewModel(Revision draftRevision, DocumentsDraftViewModel draftViewModel)
        {
            var previousCollaborations = new List<DocumentCollaboration>(draftRevision.Collaborations);

            if (draftRevision.Status == RevisionStatus.UnderCollaboration)
            {
                var collaboration = draftRevision.ActiveCollaboration;
                if (collaboration != null)
                {
                    draftViewModel.CollaborationTargetEndDate = collaboration.TargetEndDate;
                    draftViewModel.CollaborationId = collaboration.Id;

                    foreach (var collaborator in collaboration.Collaborators)
                    {
                        var collaborationUser = collaborator.User;
                        draftViewModel.Collaborators.Add(
                            new CollaboratorListViewModelItem(collaborationUser, collaborator.CollaborationRight));
                    }

                    // Remove the currently open collaboration, as it is not part of the history.
                    previousCollaborations.Remove(draftRevision.ActiveCollaboration);
                }
            }
        }

        /// <summary>
        /// Method for adding user information to the model.
        /// </summary>
        private void AddUserInformationToViewModel()
        {
            ViewModel.IsCollaborator = Document.GetUnpublishedRevision()?.ActiveCollaboration?.UserIsPartOfCollaboration(User) ?? false;
            ViewModel.CollaborationSummary = GetCollaborationSummaryViewModel();
            ViewModel.IsFromOriginator = GetDocumentOwner().Id == Document.Originator.Id;
            ViewModel.IsGroupManager =
                User.GetGroupsWithRole(AccountRole.GroupManager).Contains(_latestRevision.Document.Group);
            ViewModel.CanEditMetaData = _documentPermissionService.CanEditMetadata(Document) &&
                (Document.PaperType != PaperType.IMSM &&
                Document.PaperType != PaperType.IMSWM);
            ViewModel.CanEditDraft = _documentPermissionService.CanEditDraft(Document);
        }

        /// <summary>
        /// Retrieve the summary view model for a <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <returns>Summary view model for a <see cref="DocumentCollaboration"/>.</returns>
        private CollaborationSummaryViewModel GetCollaborationSummaryViewModel()
        {
            var collaborationViewModel = default(CollaborationSummaryViewModel);
            if (ViewModel.IsCollaborator)
            {
                var revision = Document.GetUnpublishedRevision();
                if (revision != null)
                {
                    collaborationViewModel = new CollaborationSummaryViewModel(revision.ActiveCollaboration);
                }
            }

            return collaborationViewModel;
        }

        /// <summary>
        /// Retrieves the Collaborations for the <see cref="CollaborationHistoryViewModel"/>.
        /// </summary>
        /// <returns>A view model for <see cref="CollaborationHistoryViewModel"/>.</returns>
        private CollaborationHistoryViewModel GetCollaborationHistoryViewModel()
        {
            var collaborations = _collaborationService.GetAll()
                .Where(collaboration => collaboration.Revision.Document.Id == Document.Id)
                .ToList();

            var collaborationViewModels = collaborations.Select(collaboration =>
                _collaborationHistoryItemViewModelBuilder
                .SetCollaboration(collaboration)
                .SetCurrentUser(User)
                .Build());

            var collaborationHistoryModalViewModel = new CollaborationHistoryViewModel(
                collaborationViewModels,
                Document.DocumentNumber);

            return collaborationHistoryModalViewModel;
        }

        private void AddPublishedRevisionsToViewModel()
        {
            ViewModel.Revisions = Document
                .GetPublishedRevisions()
                .Select(revision => new RevisionViewModel(revision)
                {
                    ShowCollaborationHistoryButton = CanViewCollaborationHistory(revision)
                })
                .OrderByDescending(revision => revision.RevisionNumber);
        }

        /// <summary>
        /// Checks if <see cref="User"/> can view the collaboration history of a specific <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">Revision to get collaboration history of.</param>
        /// <returns>True if can view collaboration history of the revision.</returns>
        private bool CanViewCollaborationHistory(Revision revision)
        {
            return revision.Collaborations.Any()
                && (revision.Document.Originator.Id == User.GetDocumentOwner(revision.Document.Group).Id
                    || revision.Collaborations.Any(collaboration => collaboration.Collaborators.Any(collaborator => collaborator.User.Id == User.Id)));
        }
    }
}
