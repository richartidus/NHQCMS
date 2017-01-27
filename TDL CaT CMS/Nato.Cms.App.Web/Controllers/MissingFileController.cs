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
        /// Service for working with SharePoint webs.
        /// </summary>
        private readonly ISharePointWebService _sharePointWebService;

        /// <summary>
        /// Service to use when working with <see cref="Group"/> entities.
        /// </summary>
        private readonly GroupService _groupService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MissingFileController"/> class.
        /// </summary>
        /// <param name="sharePointWebService">Service to work with SharePoint webs.</param>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public MissingFileController(ISharePointWebService sharePointWebService, ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _sharePointWebService = sharePointWebService;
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
        public PartialViewResult ResultsPartial(int id)
        {
            var missingFileBuilder = new MissingFileStatesBuilder(UnitOfWork, _sharePointWebService);

            var missingFileStates = missingFileBuilder
                .SetGroup(_groupService.GetActiveGroup(id))
                .Build();

            return PartialView("_ResultsPartial", new MissingFileStatesViewModel(missingFileStates));
        }

        /// <summary>
        /// Gets a modal to upload a missing file for a <see cref="Revision"/>.
        /// </summary>
        /// <param name="id">Data store ID of the revision to upload a missing file to.</param>
        /// <returns>Modal form to upload missing file.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.GroupsManageMissingFiles, "id", ResolverIdSource.RevisionId)]
        public PartialViewResult UploadMissingFileModal(int id)
        {
            var revision = GetRepository<Revision>().Get(id);
            return PartialView("_UploadMissingFileModal", new UploadMissingFileViewModel(revision));
        }

        /// <summary>
        /// Processes a submitted missing file upload from a modal.
        /// </summary>
        /// <param name="viewModel">Details of the missing file being uploaded.</param>
        /// <returns>200 OK on success, modal with errors otherwise.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(
            Permission.GroupsManageMissingFiles,
            nameof(UploadMissingFileViewModel.RevisionId),
            ResolverIdSource.RevisionId)]
        public PartialViewResult UploadMissingfileModal(UploadMissingFileViewModel viewModel)
        {
            if (ModelState.IsValid == false)
            {
                Response.StatusCode = 400;
            }

            var revision = GetRepository<Revision>().Get(viewModel.RevisionId);
            return PartialView("_UploadMissingFileModal", new UploadMissingFileViewModel(revision));
        }
    }
}