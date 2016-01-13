using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.ImsHeaderLogoService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.Web.Configuration;
using Nato.Cms.Data;
using System.IO;
using System.Web.Hosting;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for managing IMS header logos.
    /// </summary>
    [RequireSuperUser]
    public class ImsHeaderLogoController : CmsController
    {
        /// <summary>
        /// Service to use when working with IMS header logos.
        /// </summary>
        private readonly IImsHeaderLogoService m_imsHeaderLogoService;

        /// <summary>
        /// Creates a new IMS header logo controller.
        /// </summary>
        /// <param name="logger">Service to write log messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="membershipService">Service to use when working with ASP.NET membership.</param>
        /// <param name="profileService">Service to use when working with ASP.NET profiles.</param>
        /// <param name="imsHeaderLogoService">Service to use when working with IMS header logos.</param>
        public ImsHeaderLogoController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService, IImsHeaderLogoService imsHeaderLogoService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
            m_imsHeaderLogoService = imsHeaderLogoService;
        }

        /// <summary>
        /// Gets a view containing all IMS header logos to manage.
        /// </summary>
        /// <returns>View containing all header logos.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            return View("Index", GetViewModel());
        }

        /// <summary>
        /// Get the "confirm" modal for deleting IMS Header Logo Headers
        /// </summary>
        /// <param name="id">ID of the IMS Logo Header</param>
        /// <returns>Partial view containing the modal</returns>
        [HttpGet]
        public ActionResult DeleteModal(int id)
        {
            return PartialView("_DeleteHeaderLogoModal", new DeleteHeaderLogoViewModel(GetRepository<ImsHeaderLogo>().Get(id)));
        }

        /// <summary>
        /// Removes a logo from the database by Id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ActionResult Delete(int id)
        {
            try
            {
                var logo = GetRepository<ImsHeaderLogo>().Get(id);
                GetRepository<ImsHeaderLogo>().Delete(id);
                var imsHeaderLogoFolderRelativePath = WebConfigurationManager.AppSettings["ImsHeaderLogoRelativeFolder"];
                var imsHeaderLogoFolderFullPath = HostingEnvironment.MapPath(imsHeaderLogoFolderRelativePath);
                var location = Path.Combine(imsHeaderLogoFolderFullPath, logo.ImageFileName);
                System.IO.File.Delete(location);
            }
            catch (EntityNotFoundException) { } // No need to handle as we just need just refresh the page..

            return View("Index", GetViewModel());
        }

        /// <summary>
        /// Gets a form to create a new IMS header logo.
        /// </summary>
        /// <returns>View containing the New form.</returns>
        [HttpGet]
        public ActionResult New()
        {
            var viewModel = new ImsHeaderLogoViewModel();
            ImsHeaderLogoViewModel.PopulateCommonFields(viewModel, UnitOfWork);

            return View("New", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new IMS header logo.
        /// </summary>
        /// <param name="submittedModel">Data submitted for the new logo.</param>
        /// <returns>Redirect to Index on success, otherwise form with validation results.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New(
            [Bind(Include = "DisplayName,ImsDocumentTypeId,HeaderLogoFile")]ImsHeaderLogoViewModel submittedModel)
        {
            var result = default(ActionResult);

            try
            {
                if (!ModelState.IsValid) throw new ModelStateException();

                m_imsHeaderLogoService.CreateImsHeaderLogo(
                    submittedModel.ConvertToDomainModel(UnitOfWork), submittedModel.HeaderLogoFile.InputStream);
                result = RedirectToAction("Index");
            }
            catch (Exception exception)
            {
                HandleImsHeaderLogoActionException(exception);

                ImsHeaderLogoViewModel.PopulateCommonFields(submittedModel, UnitOfWork);
                result = View("New", submittedModel);
            }

            return result;
        }

        /// <summary>
        /// Handles exceptions thrown when performing an ImsHeaderLogo form action.
        /// Adds appropriate error message to ModelState.
        /// </summary>
        /// <param name="exceptionThrown">The exception that was thrown.</param>
        private void HandleImsHeaderLogoActionException(Exception exceptionThrown)
        {
            if (exceptionThrown is ImsHeaderLogoImageException)
            {
                AddErrorToModelState<ImsHeaderLogoViewModel>(
                    viewModel => viewModel.HeaderLogoFile, exceptionThrown.Message);
            }
            else if (exceptionThrown is NotUniqueException)
            {
                AddErrorToModelState<ImsHeaderLogoViewModel>(
                    viewModel => viewModel.DisplayName, "The display name is not unique.");
            }
            //Don't handle ModelStateException. Errors are already added for ModelState by MVC.
            else if (!(exceptionThrown is ModelStateException))
            {
                //Unknown exception, log it and show generic error message.
                LogExceptionAndAddToModelStateError(exceptionThrown);
            }
        }

        /// <summary>
        /// Builds a View Model for the Index page
        /// </summary>
        /// <returns></returns>
        private IEnumerable<ImsHeaderLogoViewModel> GetViewModel()
        {
            var viewModels = ImsHeaderLogoViewModel.ConvertToViewModels(GetRepository<ImsHeaderLogo>().Get());

            return viewModels;
        }
    }
}
