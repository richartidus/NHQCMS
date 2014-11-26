using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Classification actions.
    /// </summary>
    [RequireSuperUser]
    public class ClassificationController : Controller
    {
        /// <summary>
        /// Repository this controller will use.
        /// </summary>
        private readonly RepositoryFacade _repositoryFacade = default(RepositoryFacade);

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="repositoryFacade"></param>
        public ClassificationController(RepositoryFacade repositoryFacade)
        {
            _repositoryFacade = repositoryFacade;
        }

        /// <summary>
        /// Loads the Index view containing a list of Classifications.
        /// </summary>
        /// <returns>View containing Index page.</returns>
        public ActionResult Index()
        {
            var classifications = _repositoryFacade.ClassificationRepository.Get()
                .Select(classification => new ClassificationViewModel
                {
                    Id = classification.Id,
                    Name = classification.Name,
                    InternetTransmissible = classification.InternetTransmissible
                })
                .OrderBy(classification => classification.Name);
            return View("Index", classifications);
        }

        /// <summary>
        /// Creates a view with a blank form to create a new Classification.
        /// </summary>
        /// <returns>View with a blank new form.</returns>
        public ActionResult New()
        {
            return View("New", new ClassificationViewModel());
        }

        /// <summary>
        /// Process a passed ViewModel and create it in the database if valid.
        /// </summary>
        /// <param name="model">The ViewModel to process.</param>
        /// <returns>View if model is invalid containing passed data. Redirect to Index otherwise.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")]ClassificationViewModel model)
        {
            ActionResult returnResult = View(model);

            if (ModelState.IsValid)
            {
                var classification = ConvertToEntity(model);

                try
                {
                    _repositoryFacade.ClassificationRepository.Save(classification);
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
        /// Gets a view to update the passed Classification.
        /// </summary>
        /// <param name="id">ID of the Classification to update.</param>
        /// <returns>View with a form to update the passed Classification.</returns>
        public ActionResult Update(int id)
        {
            ActionResult view;

            try
            {
                var classification = _repositoryFacade.ClassificationRepository.Get(id);

                var viewModel = new ClassificationViewModel
                {
                    Id = classification.Id,
                    Name = classification.Name,
                    InternetTransmissible = classification.InternetTransmissible
                };

                view = View("Update", viewModel);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return view;
        }

        /// <summary>
        /// Processes the passed ViewModel and update the Classification in the database.
        /// </summary>
        /// <param name="model">The ViewModel to process.</param>
        /// <returns>View containing errors if model was invalid, redirection to Index otherwise.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(ClassificationViewModel model)
        {
            ActionResult returnView = View("Update", model);

            if (ModelState.IsValid)
            {
                var classificaiton = ConvertToEntity(model);

                try
                {
                    _repositoryFacade.ClassificationRepository.Save(classificaiton);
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
        /// Converts a ClassificationViewModel to a Classification model
        /// </summary>
        /// <param name="model">The view model to convert form</param>
        /// <returns>Classification model</returns>
        private static Classification ConvertToEntity(ClassificationViewModel model)
        {
            var classification = new Classification(model.Name, model.InternetTransmissible, model.Id);
            return classification;
        }
    }
}
