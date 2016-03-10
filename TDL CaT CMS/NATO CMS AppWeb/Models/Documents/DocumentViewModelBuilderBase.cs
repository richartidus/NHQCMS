using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Models.Documents.Enums;
using Nato.Cms.App.Web.Models.Documents.Exceptions;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Documents;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.SharePoint;
using SharePointFile = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Base class from which implementors of the <see cref="IDocumentViewModelBuilder"/>
    /// </summary>
    public abstract class DocumentViewModelBuilderBase : IDocumentViewModelBuilder
    {
        protected Document m_Document;

        /// <summary>
        /// Service to use when checking if a user has permissions on a document.
        /// </summary>
        private IDocumentPermissionService m_documentPermissionService;

        /// <summary>
        /// The SharePoint file of the draft revision of the document.
        /// </summary>
        private SharePointFile m_draftSharePointFile;

        /// <summary>
        /// Latest revision for the document or draft revision if there is no published revision.
        /// </summary>
        private Revision m_latestRevision;

        protected ILogger m_logger;

        protected IMembershipService m_membershipService;

        protected IProfileService m_profileService;

        protected ClientContext m_sharePointContext;

        protected UnitOfWork m_unitOfWork;

        protected SystemUser m_User;

        protected DocumentViewModel m_ViewModel;

        /// <summary>
        /// Name of the view that is to be used with document view model
        /// </summary>
        public abstract string ViewName { get; }

        /// <summary>
        ///
        /// </summary>
        /// <param name="document"></param>
        /// <param name="user">User retrieving the view</param>
        /// <returns></returns>
        public DocumentViewModel Build(
            Document document,
            SystemUser user,
            ClientContext sharePointContext,
            IMembershipService membershipService,
            IProfileService profileService,
            UnitOfWork unitOfWork,
            ILogger logger)
        {
            m_Document = document;
            m_User = user;
            m_sharePointContext = sharePointContext;
            m_membershipService = membershipService;
            m_profileService = profileService;
            m_unitOfWork = unitOfWork;
            m_logger = logger;
            m_ViewModel = ConstructViewModel();

            var permissionChecker = new PermissionChecker(
                unitOfWork.GetRepository<GlobalPermission>(),
                unitOfWork.GetRepository<AccountPermission>());

            var documentPermissionFactory = new DocumentPermissionServiceFactory(
                m_unitOfWork,
                permissionChecker,
                m_User);
            m_documentPermissionService = documentPermissionFactory.GetServiceForDocument(m_Document);

            LoadDraftSharePointFileIfExists();

            m_latestRevision = m_Document.GetLatestRevision() ?? m_Document.GetUnpublishedRevision();
            if (m_latestRevision == null)
            {
                throw new NoRevisionsException("Document contains no published or draft revisions.");
            }

            AddUserInformationToViewModel();
            AddGenericPropertiesToViewModel();
            AddConcretePropertiesToViewModel();
            return m_ViewModel;
        }

        /// <summary>
        /// Attempts to load the SharePoint file for the draft revision.
        /// </summary>
        private void LoadDraftSharePointFileIfExists()
        {
            try
            {
                var documentLoader = new DocumentLoader(m_sharePointContext, m_unitOfWork, m_logger);
                m_draftSharePointFile = documentLoader.GetRevisionSharePointFile(m_Document.GetUnpublishedRevision());
            }
            catch (RevisionFileNotFoundException)
            {
            }
            catch (ServerException exception)
            {
                if (exception.ServerErrorCode != SharePointErrorCode.FILE_NOT_FOUND)
                {
                    throw;
                }
            }
        }

        private void AddGenericPropertiesToViewModel()
        {
            m_ViewModel.Id = m_Document.Id;
            m_ViewModel.Title = m_Document.Title;
            m_ViewModel.DocumentNumber = GetDocumentNumber();
            m_ViewModel.SecurityClassification = m_latestRevision.Classification.Name;
            m_ViewModel.Releasability = m_latestRevision.Releasability.DisplayName;
            AddRevisionsToViewModel();
            AddDraftsToViewModel();
        }

        private void AddDraftsToViewModel()
        {
            var draftRevision = m_Document.GetUnpublishedRevision();
            if (draftRevision == null || !m_documentPermissionService.CanViewDraft(m_Document))
            {
                return;
            }

            var draftViewModel = new DocumentsDraftViewModel
            {
                DocumentId = m_Document.Id,
                RevisionStatus = draftRevision.Status,
                UserCanStartCollaborationOnDocument = m_User.CanStartCollaborationOnDocument(m_Document),
                UserHasPermissionToStartOrCancelCollaborationOnDocument =
                    m_User.CanStartCollaborationOnDocument(m_Document),
                DraftButtons = GetDraftButtons(),
                SharePointFileExists = SharePointDraftExists()
            };

            if (draftRevision.Status == RevisionStatus.UnderCollaboration)
            {
                AddCollaboratorDataToViewModel(draftRevision, draftViewModel);
            }

            if (SharePointDraftExists())
            {
                draftViewModel.CheckOutType = m_draftSharePointFile.CheckOutType;
            }

            if (SharePointDraftExists() && SharePointDraftIsCheckedOut())
            {
                var checkedOutSystemUser = GetUserDraftCheckedOutTo();
                draftViewModel.CheckedOutToCmsId = checkedOutSystemUser.CmsUser.Id;
                draftViewModel.CheckedOutTo = checkedOutSystemUser.FullName;
            }

            if (!(m_Document is ImsDocument))
            {
                draftViewModel.UserCanPublishDocument = UserCanPublishDocument(
                    draftRevision,
                    draftViewModel.CheckOutType);
            }

            m_ViewModel.Draft = draftViewModel;
        }

        /// <summary>
        /// Gets the buttons to show in the draft partial.
        /// </summary>
        /// <returns>Flag enum containing all draft buttons that need to be shown to the user.</returns>
        private DocumentDraftButtons GetDraftButtons()
        {
            var buttonsToShow = DocumentDraftButtons.None;

            if (m_documentPermissionService.CanEditDraft(m_Document) && !SharePointDraftExists())
            {
                buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.CheckIn);
            }
            else if (m_documentPermissionService.CanEditDraft(m_Document) && SharePointDraftExists() &&
                     !SharePointDraftIsCheckedOut())
            {
                buttonsToShow |= GetDraftCheckedInButtons();
            }
            else if (m_documentPermissionService.CanEditDraft(m_Document) && DraftIsCheckedOutToViewingUser())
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

            var draftRevision = m_Document.GetUnpublishedRevision();
            if (draftRevision.Status != RevisionStatus.ApprovalPending)
            {
                buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.CheckOut);
                buttonsToShow |= GetDraftCollaborationButtons(draftRevision);
            }
            else if (draftRevision.Status == RevisionStatus.ApprovalPending &&
                     RoleIsNatoOrLimitedHod(m_User.GetRoleInGroup(m_latestRevision.Meeting.Group)))
            {
                buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.Publish);
                if (!(m_Document is ImsDocument))
                {
                    buttonsToShow |= GetButtonIfUserHasPermission(DocumentDraftButtons.Reject);
                }
            }

            return buttonsToShow;
        }

        /// <summary>
        /// Checks if a role is a HoD, regardless of NATO or Limited status.
        /// </summary>
        /// <param name="role">The role to check if it is a type of HoD.</param>
        /// <returns>True if a HoD, false otherwise.</returns>
        private static bool RoleIsNatoOrLimitedHod(Role role)
        {
            return role == Role.NatoHeadOfDelegation || role == Role.LimitedHeadOfDelegation;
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

            if (draftRevision.Status == RevisionStatus.Draft && m_User.CanStartCollaborationOnDocument(m_Document))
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

            if (UserCanPublishDocument(draftRevision, m_draftSharePointFile.CheckOutType))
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
                    buttonPermission = m_Document.CheckOutInDraftPermission;
                    break;
                case DocumentDraftButtons.Publish:
                case DocumentDraftButtons.Reject:
                    buttonPermission = m_Document.PublishRejectPermission;
                    break;
                case DocumentDraftButtons.RequestPublish:
                    buttonPermission = m_Document.RequestPublishPermission;
                    break;
                case DocumentDraftButtons.View:
                    buttonPermission = m_Document.ViewDraftPermission;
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
                if (m_documentPermissionService.HasDocumentPermission(m_Document, GetPermissionForButton(button)))
                {
                    buttonBeingChecked = button;
                }
            }
            catch (GroupAccountNotFoundException)
            {
                if (m_Document.GetUnpublishedRevision().ActiveCollaboration != null)
                {
                    var usersCollaborationRight = m_Document.GetUnpublishedRevision().ActiveCollaboration.Collaborators
                        .First(collaborator => collaborator.User.Id == m_User.CmsUser.Id).CollaborationRight;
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

            var userCheckedOutTo = GetUserDraftCheckedOutTo();
            if (userCheckedOutTo != null)
            {
                viewingUserHasCheckout = userCheckedOutTo.CmsUser.Id == m_User.CmsUser.Id;
            }

            return viewingUserHasCheckout;
        }

        /// <summary>
        /// Gets the SystemUser the draft file is checked out to.
        /// </summary>
        /// <returns>SystemUser the draft file is checked out to, or null if the draft file doesn't exist/isn't checked out.</returns>
        private SystemUser GetUserDraftCheckedOutTo()
        {
            var userCheckedOutTo = default(SystemUser);

            if (SharePointDraftExists() && SharePointDraftIsCheckedOut())
            {
                m_logger.Trace("SP file is checked out. Getting user with checkout...");

                var checkedOutUser = m_draftSharePointFile.CheckedOutByUser;
                m_sharePointContext.Load(checkedOutUser);
                m_sharePointContext.ExecuteQuery();

                m_logger.Trace(
                    string.Format(
                        "Checked out user is: {0} | Email: {1}",
                        checkedOutUser.LoginName,
                        checkedOutUser.Email));

                userCheckedOutTo = SystemUser.GetUserBySharePointUser(
                    checkedOutUser,
                    m_membershipService,
                    m_profileService,
                    m_unitOfWork,
                    m_logger);
            }

            return userCheckedOutTo;
        }

        /// <summary>
        /// Checks if the SharePoint draft file is checked out.
        /// </summary>
        /// <returns>True if the draft is checked out, false if it is not or if a SharePoint draft doesn't exist.</returns>
        private bool SharePointDraftIsCheckedOut()
        {
            var fileIsCheckedOut = false;

            if (m_draftSharePointFile != null)
            {
                fileIsCheckedOut = m_draftSharePointFile.CheckOutType != CheckOutType.None;
            }

            return fileIsCheckedOut;
        }

        /// <summary>
        /// Checks if the draft revision for the document exists in SharePoint.
        /// </summary>
        /// <returns>True if the file exists in SharePoint, false otherwise.</returns>
        private bool SharePointDraftExists()
        {
            return m_draftSharePointFile != null;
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
                userValid = m_User.ParticipatingEntity.Id == draftRevision.Document.Originator.Id
                            &&
                            m_documentPermissionService.HasDocumentPermission(
                                m_Document,
                                draftRevision.Document.PublishRejectPermission);
            }
            catch (GroupAccountNotFoundException)
            {
                userValid = m_Document.GetUnpublishedRevision().ActiveCollaboration.Collaborators
                    .Any(collaborator => collaborator.User.Id == m_User.CmsUser.Id);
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
            m_ViewModel.IsCollaborator = UserIsCollaborator();
            m_ViewModel.CollaborationSummary = GetCollaborationSummaryViewModel(m_ViewModel);
            m_ViewModel.IsFromOriginator = m_User.CmsUser.GetParticipatingEntity().Id == m_Document.Originator.Id;
            m_ViewModel.IsGroupManager =
                m_User.GetGroupsWithRole(Role.GroupManager).Contains(m_latestRevision.Document.SubmittedTo());
        }

        /// <summary>
        /// Retrieve the summary view model for a <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="viewModel">View model that the returned model will be constructed from.</param>
        /// <returns>Summary view model for a <see cref="DocumentCollaboration"/>.</returns>
        private CollaborationSummaryViewModel GetCollaborationSummaryViewModel(DocumentViewModel viewModel)
        {
            var collaborationViewModel = default(CollaborationSummaryViewModel);
            if (m_ViewModel.IsCollaborator)
            {
                var revision = m_Document.GetUnpublishedRevision();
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

            if (m_Document.GetUnpublishedRevision() != null &&
                m_Document.GetUnpublishedRevision().ActiveCollaboration != null)
            {
                var revisionPermissionService = new RevisionPermissionService(
                    m_Document.GetUnpublishedRevision(),
                    m_User);
                isCollaborator = revisionPermissionService.UserIsActiveCollaborator();
            }

            return isCollaborator;
        }

        private void AddRevisionsToViewModel()
        {
            var revisions = new List<RevisionViewModel>();
            foreach (var revision in m_Document.GetPublishedRevisions())
            {
                var revisionViewModel = new RevisionViewModel()
                {
                    Id = revision.Id,
                    RevisionNumber = revision.RevisionNumber,
                    MeetingNumber = m_Document is ImsDocument ? default(int) : revision.Meeting.Number,
                    Date = revision.ApprovedDate,
                };

                if (revision.File != null)
                {
                    revisionViewModel.FileId = revision.File.Id;
                    revisionViewModel.FileName = revision.File.Name;
                }

                revisions.Add(revisionViewModel);
            }

            m_ViewModel.Revisions = revisions.OrderByDescending(r => r.RevisionNumber);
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
