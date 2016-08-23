using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for managing NATO Ranks and/or Titles.
    /// </summary>
    [RequireSuperUser]
    public class NatoRankTitleController : CmsController
    {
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
        }

        /// <summary>
        /// Default action.
        /// </summary>
        /// <returns>Returns view with all NATO Ranks and Titles</returns>
        public ActionResult Index()
        {
            var ranks = GetRepository<NatoRankTitle>()
                .Get()
                .OrderBy(natoRankTitle => natoRankTitle.Name)
                .Select(natoRankTitle => new NatoRankTitleViewModel(natoRankTitle));
            return View("Index", ranks);
        }

        /// <summary>
        /// Returns view with a form to create a new NATO Rank or Title.
        /// </summary>
        /// <returns>View with a new NATO rank or title form.</returns>
        [HttpGet]
        public ActionResult New()
        {
            var model = new NatoRankTitleViewModel();

            return View("New", model);
        }

        /// <summary>
        /// Creates a new NATO rank or title.
        /// </summary>
        /// <param name="model">NatoRankTitle model.</param>
        /// <returns>View with errors, or redirection to Index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")] NatoRankTitleViewModel model)
        {
            ActionResult returnResult = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    if (!CheckNameIsUnique(model.Name))
                    {
                        ModelState.AddModelError("Name", "Name must be unique.");
                        throw new NotUniqueException(string.Format("The name \"{0}\" already exists.", model.Name));
                    }

                    if (CheckNameIsArchived(model.Name))
                    {
                        var archivedEntity =
                            GetRepository<NatoRankTitle>()
                                .Get(true)
                                .First(
                                    rankTitle => rankTitle.Name.Equals(model.Name, StringComparison.OrdinalIgnoreCase));

                        archivedEntity.Name = model.Name;
                        archivedEntity.Archived = false;
                        archivedEntity.RankOrTitle = model.RankOrTitle.Value;

                        GetRepository<NatoRankTitle>().Save(archivedEntity);
                    }
                    else
                    {
                        GetRepository<NatoRankTitle>().Save(ConvertToEntity(model));
                    }

                    returnResult = RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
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
        public ActionResult Update(int id)
        {
            ActionResult view;

            try
            {
                var natoRankTitle = GetRepository<NatoRankTitle>().Get(id);

                var model = new NatoRankTitleViewModel(natoRankTitle);

                view = View(model);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return view;
        }

        /// <summary>
        /// Updates a NATO rank or title.
        /// </summary>
        /// <param name="model">Submitted NATO rank or title.</param>
        /// <returns>View with errors or redirection to index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(NatoRankTitleViewModel model)
        {
            ActionResult returnView = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var existingNatoRankTitle = GetRepository<NatoRankTitle>().Get(model.Id);

                    if (!existingNatoRankTitle.Name.Equals(model.Name, StringComparison.OrdinalIgnoreCase)
                        && !CheckNameIsUnique(model.Name))
                    {
                        ModelState.AddModelError("Name", "Name must be unique.");
                        throw new NotUniqueException(string.Format("The name \"{0}\" already exists.", model.Name));
                    }

                    if (CheckNameIsArchived(model.Name))
                    {
                        throw new NotUniqueException(
                            string.Format(
                                "The name \"{0}\" already exists but has been deleted. " +
                                "To re-create it create a new Rank / Title with the same name.",
                                model.Name));
                    }

                    existingNatoRankTitle.Name = model.Name;
                    existingNatoRankTitle.RankOrTitle = model.RankOrTitle.Value;

                    GetRepository<NatoRankTitle>().Save(existingNatoRankTitle);
                    returnView = RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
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
        public ActionResult Archive(int id)
        {
            ActionResult view;
            var model = default(NatoRankTitleViewModel);

            try
            {
                var entity = GetRepository<NatoRankTitle>().Get(id);
                model = new NatoRankTitleViewModel(entity);

                view = View(model);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.NotFound);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                view = View(model);
            }

            return view;
        }

        /// <summary>
        /// Deletes a NATO Rank / title.
        /// </summary>
        /// <param name="model">View model from the confirmation form.</param>
        /// <returns>Redirect to rank/title index page on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(NatoRankTitleViewModel model)
        {
            ActionResult view;

            if (ModelState.IsValid)
            {
                try
                {
                    var entity = ConvertToEntity(model);
                    GetRepository<NatoRankTitle>().Archive(entity.Id);

                    view = RedirectToAction("Index");
                }
                catch (EntityNotFoundException)
                {
                    view = new HttpStatusCodeResult(HttpStatusCode.NotFound);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    view = View(model);
                }
            }
            else
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return view;
        }

        /// <summary>
        /// Returns a view displaying all archived <see cref="NatoRankTitle"/> entities.
        /// </summary>
        /// <returns>A view displaying all archived <see cref="NatoRankTitle"/> entities.</returns>
        [HttpGet]
        public ActionResult Archived()
        {
            var archivedRankTitles = GetRepository<NatoRankTitle>()
                .Get(true)
                .Where(rankTitle => rankTitle.Archived)
                .Select(rankTitle => new NatoRankTitleViewModel(rankTitle));

            return View(archivedRankTitles);
        }

        /// <summary>
        /// Retrieve the view for reinstating a <see cref="NatoRankTitle"/> entity.
        /// </summary>
        /// <param name="id">Id of the <see cref="NatoRankTitle"/> to reinstate.</param>
        /// <returns>The view for reinstating a <see cref="NatoRankTitle"/> entity.</returns>
        [HttpGet]
        public ActionResult Reinstate(int id)
        {
            var archivedNatoRankTitle = GetRepository<NatoRankTitle>()
                .Get(id, true);

            return View(new NatoRankTitleViewModel(archivedNatoRankTitle));
        }

        /// <summary>
        /// Processes a request to reinstate a <see cref="NatoRankTitle"/> entity.
        /// </summary>
        /// <param name="viewModel">View model containing details of the </param>
        /// <returns>Redircet to <see cref="Archived"/> on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(NatoRankTitleViewModel viewModel)
        {
            var natoRankTitle = GetRepository<NatoRankTitle>()
                .Get(viewModel.Id, true);
            GetRepository<NatoRankTitle>().Archive(natoRankTitle, false);

            return RedirectToAction("Archived");
        }

        /// <summary>
        /// Converts a NatoRankTitleViewModel to a NatoRankTitle entity
        /// </summary>
        /// <param name="model">NatoRankTitleViewModel to convert</param>
        /// <returns>NatoRankTitle entity</returns>
        private static NatoRankTitle ConvertToEntity(NatoRankTitleViewModel model)
        {
            return new NatoRankTitle(model.Name, model.RankOrTitle.Value, model.Id);
        }

        /// <summary>
        /// Checks to see if the passed name is unique in the database.
        /// </summary>
        /// <param name="name">The name to check for.</param>
        /// <returns>True if the name is unique, false otherwise.</returns>
        private bool CheckNameIsUnique(string name)
        {
            var nameIsUnique =
                !GetRepository<NatoRankTitle>()
                    .Get()
                    .Any(rankTitle => rankTitle.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            return nameIsUnique;
        }

        /// <summary>
        /// Checks to see if the passed name already exists, but is in an archived state.
        /// </summary>
        /// <param name="name">The name to check for.</param>
        /// <returns>True if the name exists in the DB in an archived state, false otherwise.</returns>
        private bool CheckNameIsArchived(string name)
        {
            var nameIsArchived = GetRepository<NatoRankTitle>().Get(true).Any(
                rankTitle =>
                    rankTitle.Name.Equals(name, StringComparison.OrdinalIgnoreCase)
                    && rankTitle.Archived);
            return nameIsArchived;
        }
    }
}
