using System.Web.Security;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Users;
using Nato.Cms.App.Web.Services;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for the nav bar
    /// </summary>
    public class NavBarController : Controller
    {
        private readonly IMembershipService m_membershipService;

        private readonly IProfileService m_profileService;

        /// <summary>
        /// Repository for groups
        /// </summary>
        private readonly RepositoryFacade _repositoryFacade = default (RepositoryFacade);

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="repositoryFacade"></param>
        public NavBarController(IMembershipService membershipService, IProfileService profileService, RepositoryFacade repositoryFacade)
        {
            m_membershipService = membershipService;
            m_profileService = profileService;
            _repositoryFacade = repositoryFacade;
        }

        /// <summary>
        /// Returns the navbar
        /// </summary>
        /// <returns>Navbar as partial view</returns>
        [AllowAnonymous]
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

                var currentUser = SystemUser.GetCurrentUser(m_membershipService, m_profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository);
                var groups = currentUser.GetActiveGroups();

                var navBarModel = new NavBarModel
                {
                    Groups = groups.Select(group => new NavBarGroupModel { Id = @group.Id, Name = @group.Name }).OrderBy(x => x.Name),
                    UnreadNotifications = _repositoryFacade.NotificationRepository.Get().Where(x => x.User.Email == userEmail && x.Read == false).OrderByDescending(x => x.Time),
                    CurrentUserIsSuperUser = currentUser.SuperUser,
                    CurrentUserId = currentUser.CmsUser.Id
                };

                view = PartialView("_NavBar", navBarModel);
            }

            return view;
        }
	}
}