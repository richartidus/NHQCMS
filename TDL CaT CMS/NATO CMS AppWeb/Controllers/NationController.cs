//using Nato.Cms.App.Web.Filters;
//using Nato.Cms.App.Web.Models;
//using Nato.Cms.Data;
//using Nato.Cms.Data.Repositories;
//using Nato.Cms.Models.Domain;
//using System.Linq;
//using System.Web.Mvc;

//namespace Nato.Cms.App.Web.Controllers
//{
//    /// <summary>
//    /// Controller responsible for Nation views
//    /// </summary>
//    [RequireSuperUser]
//    public class NationController : StandardMvcControllerBase<INationRepository, NationViewModel, Nation, int>
//    {
//        /// <summary>
//        /// Repository this controller will use to get community information
//        /// </summary>
//        private readonly RepositoryFacade _repositoryFacade = default(RepositoryFacade);

//        /// <summary>
//        /// Constructor
//        /// </summary>
//        /// <param name="repositoryFacade"></param>
//        public NationController(RepositoryFacade repositoryFacade)
//            : base(repositoryFacade.NationRepository)
//        {
//            _repositoryFacade = repositoryFacade;
//        }

//        /// <summary>
//        /// Default action.
//        /// </summary>
//        /// <returns>Returns view with all nations</returns>      
//        public ActionResult Index()
//        {
//            var nations = _repositoryFacade.NationRepository.Get().Select(nation => new NationViewModel
//            {
//                Id = nation.Id,
//                Name = nation.Name,
//                Abbreviation = nation.Abbreviation,
//                ShortAbbreviation = nation.ShortAbbreviation,
//                CommunityName = nation.Community.Name
//            }).OrderBy(nation => nation.Name);
//            return View("Index", nations);
//        }

//        /// <summary>
//        /// Returns view with a form to create a new nation.
//        /// </summary>
//        /// <returns>View with a new nation form.</returns>
//        [HttpGet]
//        public ActionResult New()
//        {
//            var model = new NationViewModel();

//            model.Communities = GetCommunitiesList(model.CommunityId);

//            return View("New", model);
//        }

//         ///<summary>
//         ///convert to NationViewModel
//         ///</summary>
//         ///<param name="nation"></param>
//         ///<returns></returns>
//        protected override NationViewModel ConvertToViewModel(Nation nation)
//        {
//            var model = new NationViewModel
//            {
//                Id = nation.Id,
//                Name = nation.Name,
//                Abbreviation = nation.Abbreviation,
//                ShortAbbreviation = nation.ShortAbbreviation,
//                CommunityId = nation.CommunityId
//            };

//            model.Communities = new SelectList(_repositoryFacade.CommunityRepository.Get(), "Id", "Name", model.CommunityId);
//            return model;
//        }

//        /// <summary>
//        /// Converts a NationViewModel to a Nation model.
//        /// </summary>
//        /// <param name="model">The ViewModel to convert from.</param>
//        /// <returns>The resulting Nation model.</returns>
//        protected override Nation ConvertToDomainModel(NationViewModel model)
//        {
//            var nation = new Nation(model.Name, model.Id)
//            {
//                Abbreviation = model.Abbreviation,
//                ShortAbbreviation = model.ShortAbbreviation,
//                CommunityId = model.CommunityId
//            };

//            return nation;
//        }

//        /// <summary>
//        /// Get a SelectList of communities
//        /// </summary>
//        /// <param name="initialSelection">The option to be selected by default</param>
//        /// <returns>A SelectList of communities</returns>
//        private SelectList GetCommunitiesList(int initialSelection = 0)
//        {
//            var communityList = new SelectList(_repositoryFacade.CommunityRepository.Get(), "Id", "Name", initialSelection);
//            return communityList;
//        }

//        /// <summary>
//        /// Prepares a redirect action following successful creation of new entity in datastore
//        /// </summary>
//        /// <param name="model">Model that can be used in the redirect</param>
//        /// <returns>Redirect to route action</returns>
//        protected override RedirectToRouteResult PrepareNewActionSuccessRedirect(NationViewModel model)
//        {
//            return RedirectToAction("index");
//        }

//        /// <summary>
//        /// Prepares a view for creating a new entity using the supplied view model
//        /// </summary>
//        /// <param name="model">The model to  use in the view</param>
//        /// <returns>The prepared view</returns>
//        protected override ActionResult PrepareNewView(NationViewModel model)
//        {
//            model.Communities = GetCommunitiesList(model.CommunityId);
//            return View(model);
//        }

//        /// <summary>
//        /// Prepares the redirect following successful update of an entity
//        /// </summary>
//        /// <param name="model"></param>
//        /// <returns></returns>
//        protected override RedirectToRouteResult PrepareUpdateActionSuccessRedirect(NationViewModel model)
//        {
//            return RedirectToAction("Index");
//        }

//        /// <summary>
//        /// Prepares a view for updating an entity
//        /// </summary>
//        /// <param name="model"></param>
//        /// <returns></returns>
//        protected override ActionResult PrepareUpdateView(NationViewModel model)
//        {
//            model.Communities = GetCommunitiesList(model.CommunityId);
//            return View(model);
//        }

//        protected override ActionResult PrepareDeleteView(NationViewModel model)
//        {
//            var nation = PrimaryRepository.Get(model.Id);
//            model.CommunityName = nation.Community.Name;

//            return View(model);
//        }

//        protected override RedirectToRouteResult PrepareDeleteActionSuccessRedirect(NationViewModel model)
//        {
//            return RedirectToAction("Index");
//        }
//    }
//}