using System.Web.Security;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using System.Linq;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for the nav bar
    /// </summary>
    public class NavBarController : Controller
    {

        /// <summary>
        /// Repository for groups
        /// </summary>
        private readonly RepositoryFacade _repositoryFacade = default (RepositoryFacade);

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="repositoryFacade"></param>
        public NavBarController(RepositoryFacade repositoryFacade)
        {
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
                var groups = _repositoryFacade.GroupRepository.Get();
                var userEmail = Membership.GetUser().Email;

                var navBarModel = new NavBarModel
                {
                    Groups = groups.Select(group => new NavBarGroupModel { Id = @group.Id, Name = @group.Name }).OrderBy(x => x.Name),
                    UnreadNotifications = _repositoryFacade.NotificationRepository.Get().Where(x => x.User.Email == userEmail && x.Read == false).OrderByDescending(x => x.Time)
                };

                view = PartialView("_NavBar", navBarModel);
            }

            return view;
        }
	}
}