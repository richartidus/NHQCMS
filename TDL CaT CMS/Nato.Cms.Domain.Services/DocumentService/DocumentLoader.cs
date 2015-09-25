using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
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
        /// Logger to write logs to.
        /// </summary>
        private readonly ILogger m_logger;

        /// <summary>
        /// Service to use for checking document and user permissions.
        /// </summary>
        private readonly IPermissionChecker m_permissionChecker;

        /// <summary>
        /// Creates a new instance of DocumentLoader.
        /// </summary>
        /// <param name="context">The SharePoint context to use for SP operations.</param>
        /// <param name="unitOfWork">Unit of Work to use for database access.</param>
        /// <param name="logger">Logger for log messages.</param>
        public DocumentLoader(ClientContext context, UnitOfWork unitOfWork, ILogger logger)
        {
            logger.Trace("Entering DocumentLoader constructor.");

            m_context = context;
            m_unitOfWork = unitOfWork;
            m_logger = logger;
            m_permissionChecker = new PermissionChecker(
                unitOfWork.GetRepository<GlobalPermission>(), unitOfWork.GetRepository<AccountPermission>());
        }

        /// <summary>
        /// Gets a IEnumerable of draft revisions that a user can work with in a specific group.
        /// </summary>
        /// <param name="group">The group the drafts belong to.</param>
        /// <param name="user">The user that needs permissions to work with the drafts.</param>
        /// <returns>IEnumerable of draft revisions that the user has permission to work with.</returns>
        public IEnumerable<Revision> GetUnpublishedRevisionsForUser(CmsGroup group, SystemUser user)
        {
            var unpublishedRevisions = m_unitOfWork.GetRepository<Revision>().Get(revision =>
                revision.Meeting.Group.Id == group.Id
                && (revision.Status == RevisionStatus.Draft||revision.Status == RevisionStatus.ApprovalPending || revision.Status == RevisionStatus.UnderCollaboration));

            unpublishedRevisions = FilterUnpublishedRevisionsForRole(unpublishedRevisions, user.GetRoleInGroup(group), user.ParticipatingEntity.Id);
            unpublishedRevisions = FilterUnpublishedRevisionByPermission(unpublishedRevisions, user, group);

            return unpublishedRevisions;
        }

        /// <summary>
        /// Filters a list of unpublished revisions to remove documents that user does not have permission to view.
        /// </summary>
        /// <param name="unpublishedRevisions">The list of revisions to filter.</param>
        /// <param name="user">The user who the filtered list will be for.</param>
        /// <param name="group">The group the documents belong to.</param>
        /// <returns>List of revisions without revisions that the user cannot view.</returns>
        private IEnumerable<Revision> FilterUnpublishedRevisionByPermission(IEnumerable<Revision> unpublishedRevisions, SystemUser user, CmsGroup group)
        {
            var viewableTypes = GetViewableDraftTypesForUser(user, group);
            return unpublishedRevisions.Where(revision => viewableTypes.Contains(revision.Document.GetType().BaseType));
        }

        /// <summary>
        /// Gets a list of document types that a user has permission to view the drafts of.
        /// </summary>
        /// <param name="user">The user to get the list of types for.</param>
        /// <param name="group">The group the documents belong to and the user needs permission within.</param>
        /// <returns>List of types that the user can view the drafts of.</returns>
        private IEnumerable<Type> GetViewableDraftTypesForUser(SystemUser user, CmsGroup group)
        {
            var permissionChecker = new PermissionChecker(
                m_unitOfWork.GetRepository<GlobalPermission>(), m_unitOfWork.GetRepository<AccountPermission>());
            var groupAccount = user.GetAccountForGroup(group);

            var types = new List<Type>();

            if (permissionChecker.HasPermission(groupAccount, Permission.ChangeProposalViewDraft))
            {
                types.Add(typeof(ChangeProposal));
            }
            if (permissionChecker.HasPermission(groupAccount, Permission.ChangeProposalCommentSheetsGenerateEditDraft))
            {
                types.Add(typeof(CommentSheet));
            }
            if (permissionChecker.HasPermission(groupAccount, Permission.DocumentsViewDraftDocuments))
            {
                types.Add(typeof(Paper));
            }

            return types;
        }

        /// <summary>
        /// Filters an enumerable of draft revisions to contain only drafts a user has permission to work with.
        /// </summary>
        /// <param name="unfilteredRevisions">IEnumerable of the unfiltered draft revisions collection.</param>
        /// <param name="role">The role the user has within the group the drafts belong to.</param>
        /// <param name="participatingEntityId">Database ID of the users participating entity.</param>
        /// <returns>Filtered list depending on the users role in the group and the participating entity they belong to.</returns>
        private IEnumerable<Revision> FilterUnpublishedRevisionsForRole(IEnumerable<Revision> unfilteredRevisions, Role role, int participatingEntityId)
        {
            switch (role)
            {
                case Role.Administrator:
                case Role.GroupManager:
                    //Group administrators / managers can see all draft documents for the group, no filtering needed.
                    return unfilteredRevisions;
                case Role.NatoHeadOfDelegation:
                case Role.NatoUser:
                    //HoDs and users can only see drafts for their own nationality; filter results here.
                    return unfilteredRevisions.Where(revision => revision.Document.Originator.Id == participatingEntityId);
                default:
                    throw new NotImplementedException(
                        string.Format("User role ({0}) is not implemented for draft list filtering.", role));
            }
        }

        public File GetRevisionSharePointFile(Revision revision)
        {
            m_logger.Trace("Entering GetRevisionSharePointFile.");

            if (revision.File == null)
            {
                m_logger.Trace("Revision does not contain a file.");
                throw new RevisionFileNotFoundException("Revision does not contain a File.");
            }

            m_context.Load(m_context.Web);
            m_context.ExecuteQuery();

            var documentOwner = revision.Document.Originator;

            var fileUrl = string.Format("{0}/{1}/{2}/{3}/{4}",
                m_context.Web.ServerRelativeUrl,
                SharePointHelper.GetUrlOfString(SharePointDraftCreator.GetOwnerTypeContainerSiteTitle(documentOwner.GetType())),
                SharePointHelper.GetUrlOfString(documentOwner.Name),
                SharePointHelper.GetUrlOfString(revision.Meeting.Group.Name + " Drafts"),
                SharePointHelper.GetUrlOfString(revision.File.FullFileName));
            m_logger.Trace("File URL is: " + fileUrl);
            var file = m_context.Web.GetFileByServerRelativeUrl(fileUrl);
            m_context.Load(file);
            m_context.ExecuteQuery();

            return file;
        }
    }
}
