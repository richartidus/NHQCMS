using System.Web.Security;
using Nato.Cms.App.Web.Models;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Services;
using System;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for navigation menus.
    /// </summary>
    [AllowAnonymous]
    public class NavigationController : CmsController
    {
        public NavigationController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService) { }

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
                var groups = currentUser.GetActiveGroups();

                var navBarModel = new NavBarModel
                {
                    Groups = groups.Select(group => new NavBarGroupModel { Id = @group.Id, Name = @group.Name }).OrderBy(x => x.Name),
                    UnreadNotifications = GetRepository<Notification>().Get().Where(x => x.User.Email.ToLower() == userEmail && x.Read == false).OrderByDescending(x => x.Time),
                    CurrentUserIsSuperUser = currentUser.SuperUser,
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
                view = PartialView("_SideBar");
            }
            else
            {
                var group = GetRepository<Group>().Get(Convert.ToInt32(TempData["SideBar_GroupId"]));
                var currentUser = GetCurrentUser();

                var viewModel = new SideBarViewModel
                {
                    GroupId = group.Id,
                    GroupName = group.Name,
                    GroupLogo = "C3_Staff.png",
                    GroupUserRole = currentUser.GetRoleInGroup(group),
                    NtdlipActive = false,
                    CanCastVotes = CanCurrentUserCanVote(),
                };

                if (group.Id.Equals(3))
                    viewModel.NtdlipActive = true;

                view = PartialView("_SideBar", viewModel);
            }

            return view;
        }

        /// <summary>
        /// Determines if the currently logged in user can vote
        /// </summary>
        /// <returns>Result of query</returns>
        private bool CanCurrentUserCanVote()
        {
            return false;
        }

        [HttpPost]
        public PartialViewResult SideBarAjax(SideBarViewModel model)
        {
            var result = default(PartialViewResult);

            if (model.GroupId == null)
            {
                result = PartialView("_SideBar");
            }
            else
            {
                var group = GetRepository<Group>().Get((int)model.GroupId);
                var currentUser = GetCurrentUser();

                model.GroupId = group.Id;
                model.GroupName = group.Name;
                model.GroupLogo = "C3_Staff.png";
                model.GroupUserRole = currentUser.GetRoleInGroup(group);
                model.NtdlipActive = false;

                if (group.Id.Equals(3))
                    model.NtdlipActive = true;

                result = PartialView("_SideBar", model);
            }

            return result;
        }
    }
}