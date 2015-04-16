using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using File = Microsoft.SharePoint.Client.File;
using CmsGroup = Nato.Cms.Models.Domain.Group;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Loads files from SharePoint.
    /// </summary>
    public class DocumentLoader
    {
        /// <summary>
        /// The SharePoint context to use for SP operations.
        /// </summary>
        private readonly ClientContext m_context;

        /// <summary>
        /// Unit of Work to use when working with databases.
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// Creates a new instance of DocumentLoader.
        /// </summary>
        /// <param name="context">The SharePoint context to use for SP operations.</param>
        /// <param name="unitOfWork">Unit of Work to use for database access.</param>
        public DocumentLoader(ClientContext context, UnitOfWork unitOfWork)
        {
            m_context = context;
            m_unitOfWork = unitOfWork;
        }

        public IEnumerable<Revision> GetDraftRevisionsForRole(CmsGroup group, Account.Roles role, DocumentOwner usersParticipatingEntity)
        {
            var draftRevisions = m_unitOfWork.GetRepository<Revision>().Get(revision =>
                revision.Meeting.Group.Id == group.Id
                && revision.Status == RevisionStatus.Draft);

            draftRevisions = FilterDraftRevisionsForRole(draftRevisions, role, usersParticipatingEntity.Id);

            return draftRevisions;
        }

        private IEnumerable<Revision> FilterDraftRevisionsForRole(IEnumerable<Revision> unfilteredRevisions, Account.Roles role, int participatingEntityId)
        {
            switch (role)
            {
                case Account.Roles.Administrator:
                case Account.Roles.Manager:
                    //Group administrators / managers can see all draft documents for the group, no filtering needed.
                    return unfilteredRevisions;
                case Account.Roles.HeadOfDelegation:
                case Account.Roles.User:
                    //HoDs and users can only see drafts for their own nationality; filter results here.
                    return unfilteredRevisions.Where(revision => revision.Document.Originator.Id == participatingEntityId);
                default:
                    throw new NotImplementedException(
                        string.Format("User role ({0}) is not implemented for draft list filtering.", role));
            }
        }

        public File GetRevisionSharePointFile(Revision revision)
        {
            if (revision.File == null)
            {
                throw new RevisionFileNotFoundException("Revision does not contain a File.");
            }

            m_context.Load(m_context.Web);
            m_context.ExecuteQuery();

            var documentOwner = revision.Document.Originator;

            var fileUrl = string.Format("{0}/{1}/{2}/{3}/{4}",
                m_context.Web.ServerRelativeUrl,
                SharePointDraftCreator.GetOwnerTypeContainerSiteTitle(documentOwner.GetType().BaseType),
                SharePointHelper.GetUrlOfString(documentOwner.Name),
                SharePointHelper.GetUrlOfString(revision.Meeting.Group.Name + " Drafts"),
                SharePointHelper.GetUrlOfString(revision.File.FullFileName));
            var file = m_context.Web.GetFileByServerRelativeUrl(fileUrl);
            m_context.Load(file);
            m_context.ExecuteQuery();

            return file;
        }
    }
}
