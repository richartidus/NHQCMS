using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using System.Linq;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for handling actions releating to access requests.
    /// </summary>
    [AllowAnonymous]
    [RequireAnonymous]
    public class RequestAccessController : Controller
    {
        /// <summary>
        /// Repositories to use for DB access.
        /// </summary>
        private readonly RepositoryFacade m_repositoryFacade = default(RepositoryFacade);

        /// <summary>
        /// Create a new RequestAccessController and set repository members.
        /// </summary>
        /// <param name="repositoryFacade">Repositories to use for data access.</param>
        public RequestAccessController(RepositoryFacade repositoryFacade)
        {
            m_repositoryFacade = repositoryFacade;
        }

        /// <summary>
        /// Gets the form for a new user to request access to the system.
        /// </summary>
        /// <returns>View containing the request access form.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var model = GetModelWithPopulatedSelectLists(new RequestAccessViewModel());
            return View(model);
        }

        /// <summary>
        /// Processes a request for access to the CMS.
        /// </summary>
        /// <param name="model">The form data submitted by the user.</param>
        /// <returns>View with success message or same form if failed.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(RequestAccessViewModel model)
        {
            return View();
        }

        /// <summary>
        /// Gets the RequestAccess view model with the SelectLists filled with database data.
        /// </summary>
        /// <param name="model">The view model containing SelectLists to populate.</param>
        /// <returns>RequestAccessViewModel with populated SelectLists.</returns>
        private RequestAccessViewModel GetModelWithPopulatedSelectLists(RequestAccessViewModel model)
        {
            model.Groups = new SelectList(m_repositoryFacade.GroupRepository.Get().OrderBy(group => group.Name), "Id", "Name");
            model.UserTypes = EnumHelper.GetSelectListWithOnlyAttributes<Account.Roles>(typeof(ShowOnRequestAccessPageAttribute));

            model.Titles = new SelectList(m_repositoryFacade.NatoRankTitleRepository.Get()
                .Where(titleRank => titleRank.RankOrTitle == NatoRankTitle.RankTitle.Title)
                .OrderBy(title => title.Name), "Id", "Name");
            model.Ranks = new SelectList(m_repositoryFacade.NatoRankTitleRepository.Get()
                .Where(titleRank => titleRank.RankOrTitle == NatoRankTitle.RankTitle.Rank)
                .OrderBy(title => title.Name), "Id", "Name");

            model.Nations = new SelectList(m_repositoryFacade.NationRepository.Get().OrderBy(nation => nation.Name), "Id", "Name");

            return model;
        }
    }
}