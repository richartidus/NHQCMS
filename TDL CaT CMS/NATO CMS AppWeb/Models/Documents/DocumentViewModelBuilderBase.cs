using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Models.Documents.Exceptions;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.UserService;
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
        private SystemUser m_User;
        protected DocumentViewModel m_ViewModel;
        protected ClientContext m_sharePointContext;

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
        public DocumentViewModel Build(Document document, SystemUser user, ClientContext sharePointContext)
        {
            m_Document = document;
            m_User = user;
            m_sharePointContext = sharePointContext;
            m_ViewModel = ConstructViewModel();

            m_latestRevision = m_Document.GetLatestRevision() ?? m_Document.GetDraft();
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
            m_ViewModel.Releasability = m_latestRevision.Releasability.Name;
            AddRevisionsToViewModel();
            AddDraftsToViewModel();
        }

        private void AddDraftsToViewModel()
        {
            var draftRevision = m_Document.GetDraft();
            if (draftRevision == null)
            {
                return;
            }

            var documentLoader = new DocumentLoader(m_sharePointContext);
            var sharePointFile = default(SharePointFile);

            var draftViewModel = new DocumentsDraftViewModel
            {
                DocumentId = m_Document.Id
            };

            try
            {
                sharePointFile = documentLoader.GetRevisionSharePointFile(draftRevision);

                draftViewModel.SharePointFileExists = true;
                draftViewModel.CheckOutType = sharePointFile.CheckOutType;
                if (sharePointFile.CheckOutType != CheckOutType.None)
                {
                    m_sharePointContext.Load(sharePointFile.CheckedOutByUser);
                    m_sharePointContext.ExecuteQuery();
                    draftViewModel.CheckedOutTo = sharePointFile.CheckedOutByUser.LoginName;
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

            m_ViewModel.Draft = draftViewModel;
        }

        private void AddUserInformationToViewModel()
        {

            m_ViewModel.IsFromOriginator = m_User.CmsUser.GetParticipatingEntity().Id == m_Document.Originator.Id;
            m_ViewModel.IsGroupManager = m_User.GetRoleInGroup(m_latestRevision.Meeting.Group) == Account.Roles.Manager;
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