using System.Linq;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Domain.Services.PermissionService.Documents
{
    /// <summary>
    /// Service to check permissions for IMS documents.
    /// </summary>
    public class ImsDocumentPermissionService : BaseDocumentPermissionService
    {
        /// <summary>
        /// Checks permissions for IMS documents.
        /// </summary>
        /// <param name="permissionChecker">Permission checker service to use.</param>
        /// <param name="user">The user interacting with the document.</param>
        public ImsDocumentPermissionService(IPermissionChecker permissionChecker, SystemUser user)
            : base(permissionChecker, user) { }

        /// <summary>
        /// Gets the users manager account to check for permissions against.
        /// </summary>
        /// <param name="document">Not used.</param>
        /// <returns>Manager Group account for the user this service is for.</returns>
        protected override Account GetUserGroupAccountForDocument(Document document)
        {
            if (!User.CmsUser.IsNatoHqStaff())
            {
                throw new GroupAccountNotFoundException("User is not NATO HQ staff.");
            }

            //User needs at least 1 group account with group manager role to be able to check permissions against.
            var groupsWithGroupManagerRole = User.GetGroupsWithRole(Role.GroupManager).ToList();
            if (!groupsWithGroupManagerRole.Any())
            {
                throw new GroupAccountNotFoundException("User is not a group manager in any group.");
            }

            return User.GetAccountForGroup(groupsWithGroupManagerRole.First());
        }
    }
}
