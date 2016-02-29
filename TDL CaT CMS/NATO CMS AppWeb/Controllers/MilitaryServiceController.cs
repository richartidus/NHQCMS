using Nato.Cms.App.Web.Filters;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for CRUD operations for a <see cref="MilitaryService"/>.
    /// </summary>
    [RequireSuperUser]
    public class MilitaryServiceController : CmsController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MilitaryServiceController"/> class.
        /// </summary>
        /// <param name="logger">Service for adding log entries.</param>
        /// <param name="unitOfWork">Repositories to use for data access.</param>
        /// <param name="membershipService">Service to use when working with ASP.NET membership.</param>
        /// <param name="profileService">Service to use when accessing ASP.NET profile data.</param>
        public MilitaryServiceController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IMembershipService membershipService,
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
        }

        /// <summary>
        /// A view for viewing all <see cref="MilitaryService"/> entities.
        /// </summary>
        /// <returns>Index page containing <see cref="MilitaryService"/> entities.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var militaryServices = new List<MilitaryService>();
            militaryServices.AddRange(UnitOfWork.GetRepository<MilitaryService>().Get(true));
            return View(militaryServices);
        }

        /// <summary>
        /// A view for viewing a single <see cref="MilitaryService"/> entity.
        /// </summary>
        /// <param name="id">Id of the entity to be viewed.</param>
        /// <returns>Details page containing requested <see cref="MilitaryService"/> entity.</returns>
        [HttpGet]
        public ActionResult Details(int id)
        {
            var militaryService = UnitOfWork.GetRepository<MilitaryService>().Get(id);
            return View(militaryService);
        }
    }
}