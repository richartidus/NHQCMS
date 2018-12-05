using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.NatoRankTitles;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for managing NATO Ranks and/or Titles.
    /// </summary>
    public class NatoRankTitleController : CmsController
    {
        /// <summary>
        /// Service for interacting with <see cref="NatoRankTitle"/> entities.
        /// </summary>
        private readonly NatoRankTitleService _natoRankTitleService;

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoRankTitleController"/> class.
        /// </summary>
        /// <param name="logger">Logger for logging information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public NatoRankTitleController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _natoRankTitleService = new NatoRankTitleService(unitOfWork);
        }

        /// <summary>
        /// Default action.
        /// </summary>
        /// <returns>Returns view with all NATO Ranks and Titles</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var rankOrTitles = _natoRankTitleService.GetAll()
                .ToList()
                .OrderBy(natoRankTitle => natoRankTitle.Name)
                .Select(natoRankTitle => new NatoRankTitleItemViewModel(natoRankTitle));

            var viewModel = new NatoRankTitleViewModel(rankOrTitles)
            {
                IsSuperUser = GetCurrentUser().SuperUser
            };

            return View("Index", viewModel);
        }

        /// <summary>
        /// Returns view with a form to create a new NATO Rank or Title.
        /// </summary>
        /// <returns>View with a new NATO rank or title form.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult New()
        {
            var model = new NatoRankTitleItemViewModel();

            return View("New", model);
        }

        /// <summary>
        /// Creates a new NATO rank or title.
        /// </summary>
        /// <param name="model">NatoRankTitle model.</param>
        /// <returns>View with errors, or redirection to Index on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")] NatoRankTitleItemViewModel model)
        {
            ActionResult returnResult = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var domainModel = model.ToDomainModel();
                    _natoRankTitleService.Save(domainModel);
                    returnResult = RedirectToAction("Index");
                }
                catch (ModelInvalidException modelInvalidException)
                {
                    ModelState.AddModelErrors(modelInvalidException.ModelErrors);
                }
            }

            return returnResult;
        }

        /// <summary>
        /// Gets page to update a NATO rank or title.
        /// </summary>
        /// <param name="id">ID of the rank/title to update.</param>
        /// <returns>View with update form.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Update(int id)
        {
            var natoRankTitle = _natoRankTitleService.Get(id);
            var model = new NatoRankTitleItemViewModel(natoRankTitle);

            return View(model);
        }

        /// <summary>
        /// Updates a NATO rank or title.
        /// </summary>
        /// <param name="model">Submitted NATO rank or title.</param>
        /// <returns>View with errors or redirection to index on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Update(NatoRankTitleItemViewModel model)
        {
            ActionResult returnView = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var domainModel = model.ToDomainModel();

                    _natoRankTitleService.Save(domainModel);
                    returnView = RedirectToAction("Index");
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                }
            }

            return returnView;
        }

        /// <summary>
        /// Gets a view to confirm to delete a rank/title.
        /// </summary>
        /// <param name="id">Database ID of the rank/title to delete.</param>
        /// <returns>View containing confirmation form if rank/title is found.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archive(int id)
        {
            var unarchivedNatoRankTitle = _natoRankTitleService.Get(id);

            return View(new NatoRankTitleItemViewModel(unarchivedNatoRankTitle));
        }

        /// <summary>
        /// Deletes a NATO Rank / title.
        /// </summary>
        /// <param name="model">View model from the confirmation form.</param>
        /// <returns>Redirect to rank/title index page on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(NatoRankTitleItemViewModel model)
        {
            var natoRankTitle = _natoRankTitleService.Get(model.Id);
            _natoRankTitleService.Archive(natoRankTitle);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Returns a view displaying all archived <see cref="NatoRankTitle"/> entities.
        /// </summary>
        /// <returns>A view displaying all archived <see cref="NatoRankTitle"/> entities.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archived()
        {
            var archivedRankTitles = _natoRankTitleService
                .GetArchivedEntities()
                .Select(rankTitle => new NatoRankTitleItemViewModel(rankTitle));

            return View(archivedRankTitles);
        }

        /// <summary>
        /// Retrieve the view for reinstating a <see cref="NatoRankTitle"/> entity.
        /// </summary>
        /// <param name="id">Id of the <see cref="NatoRankTitle"/> to reinstate.</param>
        /// <returns>The view for reinstating a <see cref="NatoRankTitle"/> entity.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Reinstate(int id)
        {
            var archivedNatoRankTitle = _natoRankTitleService.Get(id, true);

            return View(new NatoRankTitleItemViewModel(archivedNatoRankTitle));
        }

        /// <summary>
        /// Processes a request to reinstate a <see cref="NatoRankTitle"/> entity.
        /// </summary>
        /// <param name="viewModel">View model containing details of the </param>
        /// <returns>Redircet to <see cref="Archived"/> on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(NatoRankTitleItemViewModel viewModel)
        {
            var natoRankTitle = _natoRankTitleService.Get(viewModel.Id, true);
            _natoRankTitleService.Archive(natoRankTitle, false);

            return RedirectToAction("Archived");
        }
    }
}
