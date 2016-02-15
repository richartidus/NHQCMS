using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Classification actions.
    /// </summary>
    [RequireSuperUser]
    public class ClassificationController : StandardMvcControllerBase<ClassificationViewModel, Classification>
    {
        public ClassificationController(
            ILogger logger, 
            UnitOfWork unitOfWork, 
            IMembershipService membershipService, 
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
        }

        /// <summary>
        /// Loads the Index view containing a list of Classifications.
        /// </summary>
        /// <returns>View containing Index page.</returns>
        public ActionResult Index()
        {
            var classifications = GetRepository<Classification>().Get()
                .Select(
                    classification => new ClassificationViewModel
                    {
                        Id = classification.Id, 
                        Name = classification.Name, 
                        InternetTransmissible = classification.InternetTransmissible
                    })
                .OrderBy(classification => classification.Name);

            return View("Index", classifications);
        }

        // <summary>
        // Creates a view with a blank form to create a new Classification.
        // </summary>
        // <returns>View with a blank new form.</returns>
        public ActionResult New()
        {
            return View("New", new ClassificationViewModel());
        }

        /// <summary>
        /// Prepares the New view.
        /// </summary>
        /// <param name="model">View model to use when preparing the view.</param>
        /// <returns>The requested view.</returns>
        protected override ActionResult PrepareNewView(ClassificationViewModel model)
        {
            return View(model);
        }

        /// <summary>
        /// Actions to perform on a successful New action.
        /// </summary>
        /// <param name="model">View model to use when creating the result.</param>
        /// <returns>Redirect to Index page.</returns>
        protected override RedirectToRouteResult PrepareNewActionSuccessRedirect(ClassificationViewModel model)
        {
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Prepares the Update view.
        /// </summary>
        /// <param name="model">View model to use when preparing the view.</param>
        /// <returns>The requested view.</returns>
        protected override ActionResult PrepareUpdateView(ClassificationViewModel model)
        {
            return View(model);
        }

        /// <summary>
        /// Actions to perform on a successful Update action.
        /// </summary>
        /// <param name="model">View model to use when creating the result.</param>
        /// <returns>Redirect to Index page.</returns>
        protected override RedirectToRouteResult PrepareUpdateActionSuccessRedirect(ClassificationViewModel model)
        {
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Prepares the Delete view.
        /// </summary>
        /// <param name="model">View model to use when preparing the view.</param>
        /// <returns>The requested view.</returns>
        protected override ActionResult PrepareDeleteView(ClassificationViewModel model)
        {
            return View(model);
        }

        /// <summary>
        /// Actions to perform on a successful Delete action.
        /// </summary>
        /// <param name="model">View model to use when creating the result.</param>
        /// <returns>Redirect to Index page.</returns>
        protected override RedirectToRouteResult PrepareDeleteActionSuccessRedirect(ClassificationViewModel model)
        {
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Converts a ClassificationViewModel to a Classification model.
        /// </summary>
        /// <param name="viewModel">The view model to convert from.</param>
        /// <returns>Classification model.</returns>
        protected override Classification ConvertToDomainModel(ClassificationViewModel viewModel)
        {
            var classification = new Classification(viewModel.Name, viewModel.InternetTransmissible, viewModel.Id);
            return classification;
        }

        /// <summary>
        /// Converts a Classification entity to a ClassificationViewModel.
        /// </summary>
        /// <param name="entity">The entity to convert from.</param>
        /// <returns>Classification view model.</returns>
        protected override ClassificationViewModel ConvertToViewModel(Classification entity)
        {
            var viewModel = new ClassificationViewModel
            {
                Id = entity.Id, 
                Name = entity.Name, 
                InternetTransmissible = entity.InternetTransmissible
            };

            return viewModel;
        }
    }
}
