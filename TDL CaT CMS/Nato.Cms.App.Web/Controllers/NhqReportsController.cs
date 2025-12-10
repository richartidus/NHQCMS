using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Groups;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for NATO HQ Reports.
    /// </summary>
    public class NhqReportsController : CmsController
    {
        /// <summary>
        /// Service for working with <see cref="Group"/> entities.
        /// </summary>
        private readonly GroupService _groupService;

        private string groupId { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="NhqReportsController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// 
        public NhqReportsController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _groupService = new GroupService(unitOfWork);
        }

        /// <summary>
        /// Gets the home page of the controller.
        /// </summary>
        /// <returns>View containing a list of reports.</returns>
        public ActionResult Index()
        {
            var currentUser = GetCurrentUser();
            var reports = new NhqReportsModel
            {
                CurrentUserIsSuperUser = currentUser.SuperUser,
                CurrentUserIsNatoHqStaff = currentUser.IsNatoSupportStaff()
            };

            reports.Groups = GetRepository<Group>().Get().OrderBy(group => group.Name)
                .Select(group =>
                new SelectListItem()
                {
                    Value = group.Id.ToString(),
                    Text = group.Name
                });

            return View("Index", reports);
        }

        /// <summary>
        /// Method for getting the results of the search.
        /// </summary>
        /// <param name="criteria">The criteria to search for.</param>
        /// <returns>The search results of the search performed.</returns>
        [HttpPost]
        public JsonResult ReportResults(int GroupId = 0)
        {
            if(GroupId > 0)
            {
                var test = GroupId;
            }
            return null;
        }
    }
}
