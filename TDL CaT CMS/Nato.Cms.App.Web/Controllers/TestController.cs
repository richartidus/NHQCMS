using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.FileStates;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    public class TestController : CmsController
    {
        public TestController(ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        [HttpGet]
        [RequireInGroupWithPermission(Permission.GroupsManage, "id")]
        public ActionResult Index(int id)
        {
            return View();
        }

        [HttpGet]
        public PartialViewResult GetPartial()
        {
            var tdlCat = GetRepository<Group>().GetTdlCat();

            var missingFileBuilder = new MissingFileStatesBuilder(
                UnitOfWork, new SharePointWebService(GetSharePointContext()));
            var details = missingFileBuilder
                .SetGroup(tdlCat)
                .Build();

            return PartialView("_RevisionFileStateResults", new RevisionFileStatesViewModel(details));
        }
    }
}