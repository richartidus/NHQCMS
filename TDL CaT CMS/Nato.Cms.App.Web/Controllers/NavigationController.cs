using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for navigation menus.
    /// </summary>
    [AllowAnonymous]
    public class NavigationController : CmsController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationController"/> class.
        /// </summary>
        /// <param name="logger">Logger this object will use</param>
        /// <param name="unitOfWork">Unit of work this controller will use</param>
        public NavigationController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Returns the top navbar.
        /// </summary>
        /// <returns>Navbar as partial view</returns>
        public PartialViewResult NavBar()
        {
            var view = default(PartialViewResult);

            if (!User.Identity.IsAuthenticated)
            {
                view = PartialView("_NavBarBlank");
            }
            else
            {
                var currentUser = GetCurrentUser();
                var isGroupManager = currentUser.Accounts.Any(a => a.AccountPermissionRole() == PermissionRole.GroupManager);
                var groups = currentUser.GetActiveGroups();

                var navBarModel = new NavBarModel
                {
                    Groups =
                        groups.Select(group => new NavBarGroupModel { Id = @group.Id, Name = @group.Name })
                            .OrderBy(x => x.Name),
                    UnreadNotifications = GetNotificationsForUser(currentUser.Id),
                    CurrentUserIsSuperUser = currentUser.SuperUser,
                    CurrentUserIsNatoHqStaff = currentUser.IsNatoSupportStaff(),
                    CurrentUserId = currentUser.Id,
                    CurrentUserIsGroupManager = isGroupManager
                };

                view = PartialView("_NavBar", navBarModel);
            }

            return view;
        }

        /// <summary>
        /// Gets the sidebar shown to the left of each page.
        /// </summary>
        /// <returns>Partial view containing the sidebar.</returns>
        public PartialViewResult SideBar()
        {
            var result = default(PartialViewResult);

            if (TempData["SideBar_GroupId"] == null)
            {
                result = PartialView("_CapabilityTeamSideBar");
            }
            else
            {
                var groupId = Convert.ToInt32(TempData["SideBar_GroupId"]);
                result = BuildSideBarView(groupId);
            }

            return result;
        }

        /// <summary>
        /// Handles ajax requests for the view model.
        /// </summary>
        /// <param name="model">View model to populate.</param>
        /// <returns>Build partial view.</returns>
        [HttpPost]
        public PartialViewResult SideBarAjax(SideBarViewModel model)
        {
            var result = default(PartialViewResult);

            if (model.GroupId == null)
            {
                result = PartialView("_CapabilityTeamSideBar");
            }
            else
            {
                result = BuildSideBarView(model.GroupId.Value);
            }

            return result;
        }

        /// <summary>
        /// Gets the notifications partial view.
        /// </summary>
        /// <returns>The notifications partial view.</returns>
        [HttpGet]
        public PartialViewResult Notifications()
        {
            //var currentUser = GetCurrentUser();
            //var notifications = GetNotificationsForUser(currentUser.Id);

            return PartialView("_Notifications", new NavBarNotificationsViewModel(new List<Notification>(), 0));
        }

        /// <summary>
        /// Produces the partial view model that is to be returned
        /// </summary>
        /// <param name="groupId">Id of the group the side bar is for</param>
        /// <returns>The correct side bar for either a Capability Team or NHQC3S</returns>
        private PartialViewResult BuildSideBarView(int groupId)
        {
            var group = GetRepository<Group>().Get(groupId);
            var viewModel = BuildViewModelForGroup(group);

            return PartialView("_CapabilityTeamSideBar", viewModel);
        }

        /// <summary>
        /// Create and return the unread notifications for a user.
        /// </summary>
        /// <param name="userId">Id of the user to retrieve the unread notifications for.</param>
        /// <returns>The unread notifications for a user.</returns>
        private NavBarNotificationsViewModel GetNotificationsForUser(int userId)
        {
            return new NavBarNotificationsViewModel(
                        GetRepository<Notification>()
                            .UnderlyingDbSet()
                            .Where(x => x.User.Id == userId && x.Read == false)
                            .OrderByDescending(x => x.Time)
                            .ToList(),
                        userId);
        }

        /// <summary>
        /// Builds the <see cref="SideBarViewModel"/> for the supplied <see cref="Group"/>.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to check.</param>
        /// <returns>The popualted <see cref="SideBarViewModel"/>.</returns>
        private SideBarViewModel BuildViewModelForGroup(Group group)
        {
            var currentUser = GetCurrentUser();

            // Is the user associated to the group?
            var currentUserRoleInGroup = default(AccountRole?);
            try
            {
                currentUserRoleInGroup = currentUser.GetRoleInGroup(group);
            }
            catch (GroupAccountNotFoundException)
            {
                // User is not in the group (i.e. they are a collaborator). Leave role in group null.
            }

            return new SideBarViewModel
            {
                GroupId = group.Id,
                GroupName = group.Name,
                GroupLogo = group.GroupLogoLocation,
                GroupUserRole = currentUserRoleInGroup,
                CanCastVotes = CurrentUserHasPermission(group, Permission.VotingVoteOnChangeProposals),
                CanManagePendingAccess = currentUserRoleInGroup != AccountRole.User,
                CanManageConfigurationItems = CurrentUserHasPermission(group, Permission.ChangeProposalManageConfigurationItems),
                CanManageMeetings = CurrentUserHasPermission(group, Permission.MeetingsManage),
                CanManageVotingPeriods = CurrentUserHasPermission(group, Permission.VotingManagePeriods),
                CanManageManageGroups = CurrentUserHasPermission(group, Permission.GroupsManage),
                CanManageMissingFiles = CurrentUserHasPermission(group, Permission.GroupsManageMissingFiles),
                CanUploadLegacyDocuments = CurrentUserHasPermission(group, Permission.DocumentsUploadLegacyDocuments),
                NtdlipActive = group.Id == 3 && currentUserRoleInGroup != null
            };
        }

        /// <summary>
        /// Determines if the currently logged in user has a specific permission.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to check.</param>
        /// <param name="permission">The <see cref="Permission"/> to check.</param>
        /// <returns>Result of query</returns>
        private bool CurrentUserHasPermission(Group group, Permission permission)
        {
            var hasPermission = false;

            try
            {
                hasPermission = UserHasGroupPermission(GetCurrentUser(), group, permission);
            }
            catch (GroupAccountNotFoundException)
            {
                // User is not in the group (i.e. they are a collaborator).
            }

            return hasPermission;
        }
    }
}
