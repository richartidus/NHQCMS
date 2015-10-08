using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Models.Documents.Enums;
using Nato.Cms.App.Web.Models.Documents.Exceptions;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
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
        /// <summary>
        /// Name of the view that is to be used with document view model 
        /// </summary>
        public abstract string ViewName
        {
            get;
        }

        protected Document m_Document;
        protected SystemUser m_User;
        protected DocumentViewModel m_ViewModel;
        protected ClientContext m_sharePointContext;
        protected UnitOfWork m_unitOfWork;
        protected IMembershipService m_membershipService;
        protected IProfileService m_profileService;
        protected ILogger m_logger;
        protected PermissionChecker m_permissionChecker;

        /// <summary>
        /// Service to use when loading files from SharePoint.
        /// </summary>
        protected DocumentLoader DocumentLoader;

        /// <summary>
        /// Latest revision for the document or draft revision if there is no published revision.
        /// </summary>
        private Revision m_latestRevision;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="document"></param>
        /// <param name="user">User retrieving the view</param>
        /// <returns></returns>
        public DocumentViewModel Build(Document document, SystemUser user,
            ClientContext sharePointContext, IMembershipService membershipService, IProfileService profileService, UnitOfWork unitOfWork, ILogger logger)
        {
            m_Document = document;
            m_User = user;
            m_sharePointContext = sharePointContext;
            m_membershipService = membershipService;
            m_profileService = profileService;
            m_unitOfWork = unitOfWork;
            m_logger = logger;
            m_ViewModel = ConstructViewModel();

            m_permissionChecker = new PermissionChecker(unitOfWork.GetRepository<GlobalPermission>(), unitOfWork.GetRepository<AccountPermission>());
            DocumentLoader = new DocumentLoader(m_sharePointContext, m_unitOfWork, m_logger);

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
            if (draftRevision == null)
            {
                return;
            }

            var draftViewModel = new DocumentsDraftViewModel
            {
                DocumentId = m_Document.Id,
                RevisionStatus = draftRevision.Status,
                UsersRole = m_User.GetRoleInGroup(m_latestRevision.Meeting.Group),
                UserCanStartCollaborationOnDocument = m_User.CanCollaborateOnDocument(m_Document),
                DraftButtons = GetDraftButtons(),
                SharePointFileExists = SharePointDraftExists()
            };

            if (draftRevision.Status == RevisionStatus.UnderCollaboration)
            {
                AddCollaboratorsToViewModel(draftRevision, draftViewModel);
            }

            try
            {
                var sharePointFile = DocumentLoader.GetRevisionSharePointFile(draftRevision);

                draftViewModel.CheckOutType = sharePointFile.CheckOutType;
                if (sharePointFile.CheckOutType != CheckOutType.None)
                {
                    m_logger.Trace("SP file is checked out. Getting user with checkout.");
                    var checkedOutUser = sharePointFile.CheckedOutByUser;
                    m_sharePointContext.Load(checkedOutUser);
                    m_sharePointContext.ExecuteQuery();
                    m_logger.Trace("Checked out user is: " + checkedOutUser.LoginName + " | Email: " + checkedOutUser.Email);

                    var checkedOutSystemUser = SystemUser.GetUserBySharePointUser(
                        checkedOutUser, m_membershipService, m_profileService, m_unitOfWork, m_logger);

                    draftViewModel.CheckedOutToCurrentUser = checkedOutSystemUser.CmsUser.Id == m_User.CmsUser.Id;
                    draftViewModel.CheckedOutToCmsId = checkedOutSystemUser.CmsUser.Id;
                    draftViewModel.CheckedOutTo = checkedOutSystemUser.FullName;
                }
            }
            catch (RevisionFileNotFoundException) { }
            catch (ServerException exception)
            {
                if (exception.ServerErrorCode != SharePointErrorCode.FILE_NOT_FOUND)
                {
                    throw;
                }
            }

            draftViewModel.UserCanPublishDocument = UserCanPublishDocument(draftRevision, draftViewModel.CheckOutType);


            m_ViewModel.Draft = draftViewModel;
        }

        /// <summary>
        /// Gets the buttons to show in the draft partial.
        /// </summary>
        /// <returns>Flag enum containing all draft buttons that need to be shown to the user.</returns>
        private DocumentDraftButtons GetDraftButtons()
        {
            var buttonsToShow = DocumentDraftButtons.None;

            if (!SharePointDraftExists())
            {
                buttonsToShow |= DocumentDraftButtons.CheckIn;
            }

            return buttonsToShow;
        }

        /// <summary>
        /// Checks if the draft revision for the document exists in SharePoint.
        /// </summary>
        /// <returns>True if the file exists in SharePoint, false otherwise.</returns>
        private bool SharePointDraftExists()
        {
            var draftExistsInSharePoint = default(bool);

            try
            {
                var draftRevision = m_Document.GetUnpublishedRevision();
                if (DocumentLoader.GetRevisionSharePointFile(draftRevision) != null)
                {
                    draftExistsInSharePoint = true;
                }
            }
            catch (RevisionFileNotFoundException)
            {
                draftExistsInSharePoint = false;
            }

            return draftExistsInSharePoint;
        }

        /// <summary>
        /// Determines whether the user can publish the document
        /// </summary>
        /// <param name="draftRevision">Revision that will be </param>
        /// <returns>Result of query</returns>
        private bool UserCanPublishDocument(Revision draftRevision, CheckOutType fileCheckOutStatus)
        {
            var userAccount = m_User.GetAccountForGroup(draftRevision.Meeting.Group);

            return draftRevision.Status == RevisionStatus.Draft
                && m_User.ParticipatingEntity.Id == draftRevision.Document.Originator.Id
                   && fileCheckOutStatus == CheckOutType.None
                   && m_permissionChecker.HasPermission(userAccount, draftRevision.Document.PublishRejectPermission);
        }

        private void AddCollaboratorsToViewModel(Revision draftRevision, DocumentsDraftViewModel draftViewModel)
        {
            var collaborationRepository = m_unitOfWork.GetRepository<DocumentCollaboration>();
            var collaboration = collaborationRepository.GetActiveCollaborationForRevision(draftRevision);

            foreach (var collaborator in collaboration.Collaborators)
            {
                draftViewModel.Collaborators.Add(new CollaboratorViewModel()
                {
                    UserId = collaborator.User.Id,
                    DisplayName =
                        string.Format("{0} {1} {2}, {3}", collaborator.User.NatoRankTitle.Name, collaborator.User.FirstName,
                            collaborator.User.LastName,
                            collaborator.User.Nationality.Abbreviation),
                    CollaborationRight = collaborator.CollaborationRight
                });
            }
        }

        private void AddUserInformationToViewModel()
        {

            m_ViewModel.IsFromOriginator = m_User.CmsUser.GetParticipatingEntity().Id == m_Document.Originator.Id;
            m_ViewModel.IsGroupManager = m_User.GetRoleInGroup(m_latestRevision.Meeting.Group) == Role.GroupManager;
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
                    MeetingNumber = revision.Meeting.Number,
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