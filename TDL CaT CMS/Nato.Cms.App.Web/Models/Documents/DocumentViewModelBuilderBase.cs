using System;
using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Models.Documents.Enums;
using Nato.Cms.App.Web.Models.Documents.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Documents;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;
using CmsUser = Nato.Cms.Domain.Models.User;
using SharePointFile = Microsoft.SharePoint.Client.File;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Base class from which implementors of the <see cref="IDocumentViewModelBuilder"/>
    /// </summary>
    public abstract class DocumentViewModelBuilderBase : IDocumentViewModelBuilder
    {
        /// <summary>
        /// Document that is used to construct the document.
        /// </summary>
        private Document _document;

        /// <summary>
        /// Service to use when checking if a user has permissions on a document.
        /// </summary>
        private IDocumentPermissionService _documentPermissionService;

        /// <summary>
        /// Service to interact with SharePoint documents.
        /// </summary>
        private IDocumentService _sharePointDocumentService;

        /// <summary>
        /// The SharePoint file of the draft revision of the document.
        /// </summary>
        private SharePointFile _draftSharePointFile;

        /// <summary>
        /// Latest revision for the document or draft revision if there is no published revision.
        /// </summary>
        private Revision _latestRevision;

        /// <summary>
        /// Logger for logging information.
        /// </summary>
        private ILogger _logger;

        /// <summary>
        /// SharePoint context for interacting with SharePoint.
        /// </summary>
        private ClientContext _sharePointContext;

        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private UnitOfWork _unitOfWork;

        /// <summary>
        /// The user that is interacting with the document.
        /// </summary>
        private CmsUser _user;

        /// <summary>
        /// The view model that is being constructed.
        /// </summary>
        private DocumentViewModel _viewModel;

        /// <summary>
        /// Gets the name of the view that is to be used with document view model
        /// </summary>
        public abstract string ViewName { get; }

        /// <summary>Construct the view model.</summary>
        /// <param name="document">Document that the view model will represent.</param>
        /// <param name="user">User retrieving the view.</param>
        /// <param name="sharePointContext">The SharePoint context for interacting with SharePoint.</param>
        /// <param name="unitOfWork">The unit of work for interacting with the database.</param>
        /// <param name="logger">Logger for logging information.</param>
        /// <returns>Constructed view model.</returns>
        public DocumentViewModel Build(
            Document document,
            CmsUser user,
            ClientContext sharePointContext,
            UnitOfWork unitOfWork,
            ILogger logger)
        {
            _document = document;
            _user = user;
            _sharePointContext = sharePointContext;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _viewModel = ConstructViewModel();
            _sharePointDocumentService = new SharePointDocumentService(_sharePointContext, _unitOfWork, _logger);

            var permissionChecker = new PermissionChecker(
                unitOfWork.GetRepository<GlobalPermission>(),
                unitOfWork.GetRepository<AccountPermission>());

            var documentPermissionFactory = new DocumentPermissionServiceFactory(
                _unitOfWork,
                permissionChecker);
            _documentPermissionService = documentPermissionFactory.GetServiceForDocument(_document, _user);

            LoadDraftSharePointFileIfExists();

            _latestRevision = _document.GetLatestPublishedRevision() ?? _document.GetUnpublishedRevision();
            if (_latestRevision == null)
            {
                throw new NoRevisionsException("Document contains no published or draft revisions.");
            }

            AddUserInformationToViewModel();
            AddGenericPropertiesToViewModel();
            AddConcretePropertiesToViewModel();
            return _viewModel;
        }

        /// <summary>
        /// Attempts to load the SharePoint file for the draft revision.
        /// </summary>
        private void LoadDraftSharePointFileIfExists()
        {
            try
            {
                var documentLoader = new DocumentLoader(_sharePointContext, _unitOfWork, _logger);
                _draftSharePointFile = documentLoader.GetRevisionDraftSharePointFile(_document.GetUnpublishedRevision());
            }
            catch (RevisionFileNotFoundException)
            {
            }
            catch (ServerException exception)
            {
                if (exception.ServerErrorCode != SharePointErrorCode.FileNotFound)
                {
                    throw;
                }
            }
        }

        private void AddGenericPropertiesToViewModel()
        {
            _viewModel.Id = _document.Id;
            _viewModel.Title = _document.Title;
            _viewModel.DocumentNumber = GetDocumentNumber();
            _viewModel.SecurityClassification = _latestRevision.Classification.Name;
            _viewModel.Releasability = _latestRevision.Releasability.DisplayName;
            AddPublishedRevisionsToViewModel();
            AddDraftsToViewModel();
        }

        private void AddDraftsToViewModel()
        {
            var draftRevision = _document.GetUnpublishedRevision();
            if (draftRevision == null || !_documentPermissionService.CanViewDraft(_document))
            {
                return;
            }

            var draftViewModel = new DocumentsDraftViewModel
            {
                DocumentId = _document.Id,
                RevisionStatus = draftRevision.Status,
                UserCanStartCollaborationOnDocument = _document.CanStartCollaborationOnDocument(_user),
                UserHasPermissionToStartOrCancelCollaborationOnDocument =
                    _document.CanStartCollaborationOnDocument(_user),
                DraftButtons = GetDraftButtons(),
                SharePointFileExists = SharePointDraftExists()
            };

            if (draftRevision.Status == RevisionStatus.UnderCollaboration)
            {
                AddCollaboratorDataToViewModel(draftRevision, draftViewModel);
            }

            if (SharePointDraftExists())
            {
                draftViewModel.CheckOutType = _draftSharePointFile.CheckOutType;
            }

            if (SharePointDraftExists() && SharePointDraftIsCheckedOut())
            {
                var checkedOutUser = _sharePointDocumentService.GetCheckedOutToUser(_document.GetUnpublishedRevision());
                draftViewModel.CheckedOutToCmsId = checkedOutUser.Id;
                draftViewModel.CheckedOutTo = checkedOutUser.FullName;
            }

            if (!(_document is ImsDocument))
            {
                draftViewModel.UserCanPublishDocument = UserCanPublishDocument(
                    draftRevision,
                    draftViewModel.CheckOutType);
            }

            _viewModel.Draft = draftViewModel;
        }

        /// <summary>
        /// Gets the buttons to show in the draft partial.
        /// </summary>
        /// <returns>Flag enum containing all draft buttons that need to be shown to the user.</returns>
        private DocumentDraftButtons GetDraftButtons()
        {
            var buttonsToShow = DocumentDraftButtons.None;

            if (_documentPermissionService.CanEditDraft(_document) && !SharePointDraftExists())
            {
                buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.CheckIn);
            }
            else if (_documentPermissionService.CanEditDraft(_document) && SharePointDraftExists() &&
                     !SharePointDraftIsCheckedOut())
            {
                buttonsToShow |= GetDraftCheckedInButtons();
            }
            else if (_documentPermissionService.CanEditDraft(_document) && DraftIsCheckedOutToViewingUser())
            {
                buttonsToShow |= GetDraftIsCheckedOutToViewingUserButtons();
            }
            else
            {
                buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.View);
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

            var draftRevision = _document.GetUnpublishedRevision();
            if (draftRevision.Status != RevisionStatus.ApprovalPending)
            {
                buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.CheckOut);
                buttonsToShow |= GetDraftCollaborationButtons(draftRevision);
            }
            else if (draftRevision.Status == RevisionStatus.ApprovalPending &&
                     _user.GetRoleInGroup(_latestRevision.Meeting.Group) == AccountRole.HeadOfDelegation)
            {
                buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.Publish);
                if (!(_document is ImsDocument))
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

            if (draftRevision.Status == RevisionStatus.Draft && _document.CanStartCollaborationOnDocument(_user))
            {
                buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.StartCollaboration);
            }

            return buttonsToShow;
        }

        /// <summary>
        /// Get draft buttons for a document which is not currently being collaborated on.
        /// </summary>
        /// <param name="draftRevision">The draft revision to get the buttons of.</param>
        /// <returns>Buttons to show if the document is not being collaborated on.</returns>
        private DocumentDraftButtons GetDraftNotCollaboratingButtons(Revision draftRevision)
        {
            var buttonsToShow = DocumentDraftButtons.None;

            if (UserCanPublishDocument(draftRevision, _draftSharePointFile.CheckOutType))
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
                    buttonPermission = _document.CheckOutInDraftPermission;
                    break;
                case DocumentDraftButtons.Publish:
                case DocumentDraftButtons.Reject:
                    buttonPermission = _document.PublishRejectPermission;
                    break;
                case DocumentDraftButtons.RequestPublish:
                    buttonPermission = _document.RequestPublishPermission;
                    break;
                case DocumentDraftButtons.View:
                    buttonPermission = _document.ViewDraftPermission;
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
                if (_documentPermissionService.HasDocumentPermission(_document, GetPermissionForButton(button)))
                {
                    buttonBeingChecked = button;
                }
            }
            catch (GroupAccountNotFoundException)
            {
                if (_document.GetUnpublishedRevision().ActiveCollaboration != null)
                {
                    var usersCollaborationRight = _document.GetUnpublishedRevision().ActiveCollaboration.Collaborators
                        .First(collaborator => collaborator.User.Id == _user.Id).CollaborationRight;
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

            var userCheckedOutTo = _sharePointDocumentService.GetCheckedOutToUser(_document.GetUnpublishedRevision());
            if (userCheckedOutTo != null)
            {
                viewingUserHasCheckout = userCheckedOutTo.Id == _user.Id;
            }

            return viewingUserHasCheckout;
        }

        /// <summary>
        /// Checks if the SharePoint draft file is checked out.
        /// </summary>
        /// <returns>True if the draft is checked out, false if it is not or if a SharePoint draft doesn't exist.</returns>
        private bool SharePointDraftIsCheckedOut()
        {
            var fileIsCheckedOut = false;

            if (_draftSharePointFile != null)
            {
                fileIsCheckedOut = _draftSharePointFile.CheckOutType != CheckOutType.None;
            }

            return fileIsCheckedOut;
        }

        /// <summary>
        /// Checks if the draft revision for the document exists in SharePoint.
        /// </summary>
        /// <returns>True if the file exists in SharePoint, false otherwise.</returns>
        private bool SharePointDraftExists()
        {
            return _draftSharePointFile != null;
        }

        /// <summary>
        /// Determines whether the user can publish the document
        /// </summary>
        /// <param name="draftRevision">Revision that will be </param>
        /// <returns>Result of query</returns>
        private bool UserCanPublishDocument(Revision draftRevision, CheckOutType fileCheckOutStatus)
        {
            var documentStatusValid = draftRevision.Status == RevisionStatus.Draft &&
                                      fileCheckOutStatus == CheckOutType.None;
            var userValid = false;
            try
            {
                userValid = _user.GetParticipatingEntity().Id == draftRevision.Document.Originator.Id
                            &&
                            _documentPermissionService.HasDocumentPermission(
                                _document,
                                draftRevision.Document.PublishRejectPermission);
            }
            catch (GroupAccountNotFoundException)
            {
                userValid = _document.GetUnpublishedRevision().ActiveCollaboration.Collaborators
                    .Any(collaborator => collaborator.User.Id == _user.Id);
            }
            catch (NotSupportedException)
            {
            }

            return documentStatusValid && userValid;
        }

        private void AddCollaboratorDataToViewModel(Revision draftRevision, DocumentsDraftViewModel draftViewModel)
        {
            var collaboration = draftRevision.ActiveCollaboration;

            draftViewModel.CollaborationTargetEndDate = collaboration.TargetEndDate;

            foreach (var collaborator in collaboration.Collaborators)
            {
                draftViewModel.Collaborators.Add(
                    new CollaboratorViewModel()
                    {
                        UserId = collaborator.User.Id,
                        DisplayName =
                            string.Format(
                                "{0} {1} {2}, {3}",
                                collaborator.User.NatoRankTitle.Name,
                                collaborator.User.FirstName,
                                collaborator.User.LastName,
                                collaborator.User.Nationality.Abbreviation),
                        CollaborationRight = collaborator.CollaborationRight
                    });
            }
        }

        private void AddUserInformationToViewModel()
        {
            _viewModel.IsCollaborator = UserIsCollaborator();
            _viewModel.CollaborationSummary = GetCollaborationSummaryViewModel();
            _viewModel.IsFromOriginator = _user.GetParticipatingEntity().Id == _document.Originator.Id;
            _viewModel.IsGroupManager =
                _user.GetGroupsWithRole(AccountRole.GroupManager).Contains(_latestRevision.Document.SubmittedTo());
        }

        /// <summary>
        /// Retrieve the summary view model for a <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <returns>Summary view model for a <see cref="DocumentCollaboration"/>.</returns>
        private CollaborationSummaryViewModel GetCollaborationSummaryViewModel()
        {
            var collaborationViewModel = default(CollaborationSummaryViewModel);
            if (_viewModel.IsCollaborator)
            {
                var revision = _document.GetUnpublishedRevision();
                if (revision != null)
                {
                    collaborationViewModel = new CollaborationSummaryViewModel(revision.ActiveCollaboration);
                }
            }

            return collaborationViewModel;
        }

        /// <summary>
        /// If the current user is a collaborator on the document if there is a draft.
        /// </summary>
        /// <returns>True if the user is a collaborator, false otherwise.</returns>
        private bool UserIsCollaborator()
        {
            var isCollaborator = false;

            if (_document.GetUnpublishedRevision() != null &&
                _document.GetUnpublishedRevision().ActiveCollaboration != null)
            {
                var revisionPermissionService = new RevisionPermissionService(
                    _document.GetUnpublishedRevision(),
                    _user);
                isCollaborator = revisionPermissionService.UserIsActiveCollaborator();
            }

            return isCollaborator;
        }

        private void AddPublishedRevisionsToViewModel()
        {
            _viewModel.Revisions = _document
                .GetPublishedRevisions()
                .Select(revision => new RevisionViewModel(revision))
                .OrderByDescending(revision => revision.RevisionNumber);
        }

        /// <summary>
        /// Constructs the view model
        /// </summary>
        public abstract DocumentViewModel ConstructViewModel();

        /// <summary>
        /// Add properties specific to implementation of the view model
        /// </summary>
        public abstract void AddConcretePropertiesToViewModel();

        public abstract string GetDocumentNumber();
    }
}
