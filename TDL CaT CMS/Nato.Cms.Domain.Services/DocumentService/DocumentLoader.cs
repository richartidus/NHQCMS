using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Logging;
using CmsGroup = Nato.Cms.Domain.Models.Group;
using CmsUser = Nato.Cms.Domain.Models.User;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Find draft files for a group.
    /// </summary>
    public class DocumentLoader
    {
        /// <summary>
        /// Unit of Work to use when working with databases.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Service to use for checking document and user permissions.
        /// </summary>
        private readonly IPermissionChecker _permissionChecker;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentLoader"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for database access.</param>
        /// <param name="logger">Logger for log messages.</param>
        public DocumentLoader(UnitOfWork unitOfWork, ILogger logger)
        {
            logger.Trace("Entering DocumentLoader constructor.");

            _unitOfWork = unitOfWork;
            _permissionChecker = new PermissionChecker(unitOfWork.GetRepository<GlobalPermission>(), unitOfWork.GetRepository<AccountPermission>());
        }

        /// <summary>
        /// Gets a IEnumerable of draft revisions that a user can work with in a specific group.
        /// </summary>
        /// <param name="group">The group the drafts belong to.</param>
        /// <param name="user">The user that needs permissions to work with the drafts.</param>
        /// <returns>IEnumerable of draft revisions that the user has permission to work with.</returns>
        public IEnumerable<Revision> GetUnpublishedRevisionsForUser(CmsGroup group, CmsUser user)
        {
            var unpublishedRevisions = _unitOfWork.GetRepository<Revision>().Get(
                revision =>
                    revision.Meeting.Group.Id == group.Id
                    &&
                    (revision.Status == RevisionStatus.Draft || revision.Status == RevisionStatus.ApprovalPending ||
                     revision.Status == RevisionStatus.UnderCollaboration));

            unpublishedRevisions = FilterUnpublishedRevisionsForRole(
                unpublishedRevisions,
                user.GetRoleInGroup(group),
                user.GetParticipatingEntity().Id);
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
        private IEnumerable<Revision> FilterUnpublishedRevisionByPermission(
            IEnumerable<Revision> unpublishedRevisions,
            CmsUser user,
            CmsGroup group)
        {
            var groupAccount = group.GetAccount(user);
            var usersGroupPermissions = _permissionChecker.GetAllAccountPermissions(groupAccount);
            return
                unpublishedRevisions.Where(
                    revision => usersGroupPermissions.Contains(revision.Document.ViewDraftPermission));
        }

        /// <summary>
        /// Filters an enumerable of draft revisions to contain only drafts a user has permission to work with.
        /// </summary>
        /// <param name="unfilteredRevisions">IEnumerable of the unfiltered draft revisions collection.</param>
        /// <param name="role">The role the user has within the group the drafts belong to.</param>
        /// <param name="participatingEntityId">Database ID of the users participating entity.</param>
        /// <returns>Filtered list depending on the users role in the group and the participating entity they belong to.</returns>
        private IEnumerable<Revision> FilterUnpublishedRevisionsForRole(
            IEnumerable<Revision> unfilteredRevisions,
            AccountRole role,
            int participatingEntityId)
        {
            switch (role)
            {
                case AccountRole.GroupManager:

                    // Group administrators / managers can see all draft documents for the group, no filtering needed.
                    return unfilteredRevisions;
                case AccountRole.HeadOfDelegation:
                case AccountRole.User:

                    // HoDs and users can only see drafts for their own nationality; filter results here.
                    return
                        unfilteredRevisions.Where(revision => revision.Document.Originator.Id == participatingEntityId);
                default:
                    throw new NotImplementedException(
                        string.Format("User role ({0}) is not implemented for draft list filtering.", role));
            }
        }
    }
}
