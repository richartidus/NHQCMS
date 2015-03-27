using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.App.Web.Users;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Base class from which implementors of the <see cref="IDocumentViewModelBuilder"/>
    /// </summary>
    public abstract class DocumentViewModelBuilderBase:IDocumentViewModelBuilder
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="document"></param>
        /// <param name="user">User retrieving the view</param>
        /// <returns></returns>
        public DocumentViewModel Build(Document document, SystemUser user)
        {
            m_Document = document;
            m_User = user;
            m_ViewModel = ConstructViewModel();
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
            m_ViewModel.SecurityClassification = m_Document.GetLatestRevision().Classification.Name;
            m_ViewModel.Releasability = m_Document.GetLatestRevision().Releasability.Name;
            AddRevisionsToViewModel();
           
        }

        private void AddUserInformationToViewModel()
        {
            
            m_ViewModel.IsFromOriginator = m_User.CmsUser.GetParticipatingEntity().Id == m_Document.Originator.Id;
            m_ViewModel.IsGroupManager = m_User.GetRoleInGroup(m_Document.GetLatestRevision().Meeting.Group) ==
                                       Account.Roles.Manager;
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