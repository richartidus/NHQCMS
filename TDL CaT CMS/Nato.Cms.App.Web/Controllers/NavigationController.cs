using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for navigation menus.
    /// </summary>
    [AllowAnonymous]
    public class NavigationController : CmsController
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Logger this object will use</param>
        /// <param name="unitOfWork">Unit of work this controller will use</param>
        /// <param name="membershipService">Membership service to be used</param>
        /// <param name="profileService">Profile service to used</param>
        public NavigationController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IMembershipService membershipService,
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
        }

        /// <summary>
        /// Returns the navbar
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
                var userEmail = Membership.GetUser().Email.ToLower();

                var currentUser = GetCurrentUser();
                var groups = currentUser.CmsUser.GetActiveGroups();

                var navBarModel = new NavBarModel
                {
                    Groups =
                        groups.Select(group => new NavBarGroupModel { Id = @group.Id, Name = @group.Name })
                            .OrderBy(x => x.Name),
                    UnreadNotifications =
                        GetRepository<Notification>()
                            .Get()
                            .Where(x => x.User.Email.ToLower() == userEmail && x.Read == false)
                            .OrderByDescending(x => x.Time),
                    CurrentUserIsSuperUser = currentUser.CmsUser.SuperUser,
                    CurrentUserIsNatoHqStaff = currentUser.CmsUser.IsNatoHqStaff(),
                    CurrentUserId = currentUser.CmsUser.Id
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
            var view = default(PartialViewResult);

            if (TempData["SideBar_GroupId"] == null)
            {
                view = PartialView("_CapabilityTeamSideBar");
            }
            else
            {
                var groupId = Convert.ToInt32(TempData["SideBar_GroupId"]);
                view = BuildSideBarView(groupId);
            }

            return view;
        }

        /// <summary>
        /// Produces the partial view model that is to be returned
        /// </summary>
        /// <param name="groupId">Id of the group the side bar is for</param>
        /// <returns>The correct side bar for either a Capability Team or NHQC3S</returns>
        private PartialViewResult BuildSideBarView(int groupId)
        {
            var returnValue = default(PartialViewResult);
            var group = GetRepository<Group>().Get(groupId);
            var viewModel = BuildViewModelForGroup(group);

            if (group is CapabilityTeam)
            {
                returnValue = PartialView("_CapabilityTeamSideBar", viewModel);
            }
            else
            {
                returnValue = PartialView("_NHQC3SSideBar", viewModel);
            }

            return returnValue;
        }

        /// <summary>
        /// Builds the side bar view model for the supplied group
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        private SideBarViewModel BuildViewModelForGroup(Group group)
        {
            var currentUser = GetCurrentUser();
            var currentUserRoleInGroup = default(Role?);

            try
            {
                currentUserRoleInGroup = currentUser.CmsUser.GetRoleInGroup(group);
            }
            catch (GroupAccountNotFoundException)
            {
                // User is not in the group (i.e. they are a collaborator). Leave role in group null.
            }

            var viewModel = new SideBarViewModel
            {
                GroupId = group.Id,
                GroupName = group.Name,
                GroupLogo = group.GroupLogoLocation,
                GroupUserRole = currentUserRoleInGroup,
                NtdlipActive = false,
                CanCastVotes = CanCurrentUserCanVote(group),
            };

            if (group.Id.Equals(3) && viewModel.GroupUserRole != null)
            {
                viewModel.NtdlipActive = true;
            }

            return viewModel;
        }

        /// <summary>
        /// Determines if the currently logged in user can vote
        /// </summary>
        /// <returns>Result of query</returns>
        private bool CanCurrentUserCanVote(Group group)
        {
            var userCanVote = false;
            try
            {
                userCanVote = UserHasGroupPermission(GetCurrentUser(), group, Permission.VotingVoteOnChangeProposals);
            }
            catch (GroupAccountNotFoundException)
            {
                // User is not in the group (i.e. they are a collaborator). Leave can vote false.
            }

            return userCanVote;
        }

        /// <summary>
        /// Handles ajax requests for the view model
        /// </summary>
        /// <param name="model">View model to populate</param>
        /// <returns>Build partial view</returns>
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
    }
}
