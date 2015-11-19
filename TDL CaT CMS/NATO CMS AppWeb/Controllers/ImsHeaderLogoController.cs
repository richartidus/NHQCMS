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
    /// Controller for managing IMS header logos.
    /// </summary>
    [RequireSuperUser]
    public class ImsHeaderLogoController : CmsController
    {
        /// <summary>
        /// Creates a new IMS header logo controller.
        /// </summary>
        /// <param name="logger">Service to write log messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="membershipService">Service to use when working with ASP.NET membership.</param>
        /// <param name="profileService">Service to use when working with ASP.NET profiles.</param>
        public ImsHeaderLogoController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService) { }

        /// <summary>
        /// Gets a view containing all IMS header logos to manage.
        /// </summary>
        /// <returns>View containing all header logos.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var viewModels = ImsHeaderLogoViewModel.ConvertToViewModels(GetRepository<ImsHeaderLogo>().Get());
            return View("Index", viewModels);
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
    }
}
