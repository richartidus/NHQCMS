using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.MissingFile;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.FileStates;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for working with missing files within SharePoint.
    /// </summary>
    public class MissingFileController : CmsController
    {
        /// <summary>
        /// Service to use when working with <see cref="Group"/> entities.
        /// </summary>
        private readonly GroupService _groupService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MissingFileController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public MissingFileController(ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _groupService = new GroupService(unitOfWork);
        }

        /// <summary>
        /// Gets the index view.
        /// </summary>
        /// <param name="id">Data store ID of the <see cref="Group"/> to find missing files for.</param>
        /// <returns>View containing link to search for missing files.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.GroupsManageMissingFiles, "id")]
        [GroupSideBar("id")]
        public ActionResult Index(int id)
        {
            return View(id);
        }

        /// <summary>
        /// Gets a view containing missing files in a <see cref="Group"/>.
        /// </summary>
        /// <param name="id">Data store ID of the <see cref="Group"/> to find missing files for.</param>
        /// <returns>Partial view containing missing file results.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.GroupsManageMissingFiles, "id")]
        public PartialViewResult GetPartial(int id)
        {
            var missingFileBuilder = new MissingFileStatesBuilder(
                UnitOfWork, new SharePointWebService(GetSharePointContext()));

            var missingFileStates = missingFileBuilder
                .SetGroup(_groupService.GetActiveGroup(id))
                .Build();

            return PartialView("_MissingFileStatesResults", new MissingFileStatesViewModel(missingFileStates));
        }
    }
}