using System.Web.Security;
using Nato.Cms.App.Web.Models;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Users;
using Nato.Cms.App.Web.Services;
using System;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.MembershipService;
using Nato.Cms.Models.Domain;
using User = Microsoft.SharePoint.Client.User;
using CmsUser = Nato.Cms.Models.Domain.User;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for navigation menus.
    /// </summary>
    [AllowAnonymous]
    public class NavigationController : CmsController
    {
        private readonly IMembershipService m_membershipService;

        private readonly IProfileService m_profileService;

        
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="repositoryFacade"></param>
        public NavigationController(IMembershipService membershipService, IProfileService profileService, UnitOfWork unitOfWork):base(unitOfWork)
        {
            m_membershipService = membershipService;
            m_profileService = profileService;
           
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
                var userEmail = Membership.GetUser().Email;

                var currentUser = SystemUser.GetCurrentUser(m_membershipService, m_profileService, GetRepository<Cms.Models.Domain.User>(),GetRepository<Account>());
                var groups = currentUser.GetActiveGroups();

                var navBarModel = new NavBarModel
                {
                    Groups = groups.Select(group => new NavBarGroupModel { Id = @group.Id, Name = @group.Name }).OrderBy(x => x.Name),
                    UnreadNotifications = GetRepository<Notification>().Get().Where(x => x.User.Email == userEmail && x.Read == false).OrderByDescending(x => x.Time),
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
                var currentUser = SystemUser.GetCurrentUser(m_membershipService, m_profileService, GetRepository<Cms.Models.Domain.User>(), GetRepository<Account>());

                var viewModel = new SideBarViewModel
                {
                    GroupId = group.Id,
                    GroupName = group.Name,
                    GroupLogo = "C3_Staff.png",
                    GroupUserRole = currentUser.GetRoleInGroup(group),
                    NtdlipActive = false
                };

                if (group.Id.Equals(3))
                    viewModel.NtdlipActive = true;

                view = PartialView("_SideBar", viewModel);
            }

            return view;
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
                var currentUser = SystemUser.GetCurrentUser(m_membershipService, m_profileService,
                    GetRepository<CmsUser>(), GetRepository<Account>());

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