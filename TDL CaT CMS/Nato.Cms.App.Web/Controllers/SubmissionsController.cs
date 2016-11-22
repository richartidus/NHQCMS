using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Builders;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.Meetings;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    public class SubmissionsController : CmsController
    {
        public SubmissionsController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Returns a view containing list of meetings from which users can select to view document submissions
        /// </summary>
        /// <param name="id">Database ID of the group to get meetings for.</param>
        /// <returns>View containing a list of meetings for the group.</returns>
        [GroupSideBar("id")]
        [RequireInGroup("id")]
        public ActionResult MeetingList(int id)
        {
            var model = new MeetingListViewModel();
            var view = default(ActionResult);

            try
            {
                var group = GetRepository<Group>().Get(id);
                model.GroupName = group.Name;
                var meetings =
                    GetRepository<Meeting>()
                        .Get(m => m.Group.Id == id && m.End > new DateTime(1993, 07, 01))
                        .OrderByDescending(m => m.Start);
                var modelConverter = new MeetingModelConverter();
                model.Meetings =
                    meetings.Select(
                        m =>
                            modelConverter.ConvertToViewModel(m, GetRepository<Record>().Get(r => r.Meeting.Id == m.Id)));
                view = View(model);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.NotFound);
            }

            return view;
        }

        /// <summary>
        /// Shows all the documents that are under Draft for that particular user
        /// </summary>
        /// <returns>View, with all the documents in a model</returns>
        public ActionResult DraftSubmissions()
        {
            var draftSubmissionViewModel = new DraftSubmissionsViewModelBuilder(UnitOfWork)
                .WithUser(GetCurrentUser())
                .Build();

            return View(draftSubmissionViewModel);
        }
    }
}
