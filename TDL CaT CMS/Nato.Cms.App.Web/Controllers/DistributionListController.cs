using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.DistributionLists;
using Nato.Cms.Domain.Models.DistributionLists;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.DistributionLists;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for actions related to <see cref="DistributionList"/>.
    /// </summary>
    [RequireSuperUser]
    public class DistributionListController : CmsController
    {
        /// <summary>
        /// Service to work with <see cref="DistributionList"/> objects.
        /// </summary>
        private readonly DistributionListService _distributionListService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DistributionListController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        public DistributionListController(ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _distributionListService = new DistributionListService(unitOfWork);
        }

        /// <summary>
        /// Gets a list of all available <see cref="DistributionList"/>s.
        /// </summary>
        /// <returns>View containing table of results.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var distributionLists = _distributionListService
                .Get()
                .Select(distributionList => new DistributionListViewModel(distributionList));

            return View(distributionLists);
        }
    }
}