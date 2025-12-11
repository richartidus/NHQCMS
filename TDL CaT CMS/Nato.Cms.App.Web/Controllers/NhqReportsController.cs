using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.NhqReports;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Logging;
using Group = Nato.Cms.Domain.Models.Group;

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
            var reports = new NhqReportsViewModel();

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
        /// <param name="groupId">The id of the group, if selected.</param>
        /// <returns>The search results of the search performed.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult ReportResults(int groupId = 0)
        {
            IEnumerable<GroupUserInfoViewModel> groupUserInfo = new List<GroupUserInfoViewModel>();

            if (groupId == 0)
            {
                var groups = GetRepository<Group>().Get().OrderBy(group => group.Name);

                foreach (var group in groups)
                {
                    groupUserInfo = groupUserInfo.Concat(GetParticipantsForGroup(group));
                }
            }
            else
            {
                var group = GetRepository<Group>().Get(groupId);
                groupUserInfo = GetParticipantsForGroup(group);
            }

            var jsonSerializer = new JavaScriptSerializer();
            var json = string.Empty;

            var jsonContainer = new JsonContainer()
            {
                Values = groupUserInfo,
                Success = true
            };

            try
            {
                json = jsonSerializer.Serialize(jsonContainer);
            }
            catch (InvalidOperationException exception)
            {
                Logger.Warn(exception.Message);
                json = GetJsonErrorContainerResult("Query range is too large for data set. Please reduce query range.");
            }

            return new ContentResult
            {
                Content = json,
                ContentType = "application/json"
            };
        }

        /// <summary>
        /// Gets a list of active participants for the passed group.
        /// </summary>
        /// <param name="group">The group to get the participants for.</param>
        /// <returns>List of GroupUserInfoViewModel.</returns>
        private IEnumerable<GroupUserInfoViewModel> GetParticipantsForGroup(Group group)
        {
            var accounts = GetRepository<Account>().Get()
                .Where(account =>
                    account.Group.Id == group.Id
                    && account.Status == AccountStatus.Activated)
                .OrderBy(account => account.User.LastName);

            return accounts.Select(account => new GroupUserInfoViewModel(group, account.User));
        }

        /// <summary>
        /// Retrieve a <see cref="JsonContainer"/> error result in a JSON format.
        /// </summary>
        /// <param name="message">Message to use as the <see cref="JsonContainer.ErrorMessage"/> value.</param>
        /// <returns>JSON object with <see cref="JsonContainer"/> error value.</returns>
        private string GetJsonErrorContainerResult(string message)
        {
            var jsonSerializer = new JavaScriptSerializer();
            var jsonContainer = new JsonContainer
            {
                ErrorMessage = message
            };

            return jsonSerializer.Serialize(jsonContainer);
        }
    }
}
