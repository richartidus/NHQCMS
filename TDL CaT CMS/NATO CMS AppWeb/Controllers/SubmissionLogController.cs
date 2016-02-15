using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for displaying the Meeting Submission Log.
    /// </summary>
    public class SubmissionLogController : CmsController
    {
        /// <summary>
        /// Contains all the distinct dates for the view.
        /// </summary>
        private List<DateTime> m_distinctDates = new List<DateTime>();

        /// <summary>
        /// Containing the Meeting asked for.
        /// </summary>
        private Meeting m_meeting;

        /// <summary>
        /// Containing all the Documents for a meeting.
        /// </summary>
        private List<Revision> m_RevisionsSubmittedDuringMeeting = new List<Revision>();

        public SubmissionLogController(
            ILogger logger, 
            UnitOfWork unitOfWork, 
            IMembershipService membershipService, 
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
        }

        /// <summary>
        /// For a given group, resolve the Meeting for Meeting status either being open or closed.
        /// If this is not null, return the Log, else return the error page.
        /// </summary>
        /// <param name="id">The Id of the group that the user has selected.</param>
        [RequireGroupPermission(Permission.SubmissionsViewLog, "id")]
        public ActionResult Index(int id)
        {
            var latestMeetingForGroup = GetRepository<Meeting>()
                .Get(
                    m =>
                        m.Group.Id == id
                        && m.Status == MeetingStatus.Open
                        || m.Status == MeetingStatus.Closed)
                .OrderByDescending(m => m.End)
                .FirstOrDefault();

            if (latestMeetingForGroup == null)
            {
                return RedirectToAction("Error", "SubmissionLog", new { id = id });
            }
            else
            {
                return RedirectToAction("Log", "SubmissionLog", new { id = latestMeetingForGroup.Id });
            }
        }

        /// <summary>
        /// Displays the error page for no open or closed meetings.
        /// </summary>
        [GroupSideBar("id", GroupIdSource.GroupId)]
        [RequireGroupPermission(Permission.SubmissionsViewLog, "id")]
        public ActionResult Error(int id)
        {
            return View("Error");
        }

        /// <summary>
        /// Page that displays the Meeting Log.
        /// </summary>
        /// <param name="id">Id of the Meeting that the log should be generated for.</param>
        /// <returns>Populated view-model for Meeting.</returns>
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        [RequireGroupPermission(Permission.SubmissionsViewLog, "id", GroupIdSource.MeetingId)]
        public ActionResult Log(int id)
        {
            // get meeting
            m_meeting = GetRepository<Meeting>().Get(id);

            // get documents for meeting
            PopulateRevisionsSubmittedAtMeeting();

            // build up view model and return to view
            var viewModel = new MeetingLogViewModel
            {
                DocumentRevisions = BuildMeetingLogViewModel(), 
                DocumentType = GetRepository<DocumentType>().Get(), 
                GroupName = m_meeting.Group.Name, 
                MeetingNumber = m_meeting.Number, 
                OtherMeetings = GetOtherMeetings()
            };

            return View(viewModel);
        }

        /// <summary>
        /// Generates a list of Meetings that can be chosen.
        /// Does not include meetings older than 2011-05-11
        /// Does not include pending meetings.
        /// </summary>
        /// <returns></returns>
        private List<SelectListItem> GetOtherMeetings()
        {
            var selectList = new List<SelectListItem>();
            var meetingsToDisplay = GetRepository<Meeting>()
                .Get(
                    m => m.Group.Id == m_meeting.Group.Id
                         && (m.Status == MeetingStatus.Open || m.Status == MeetingStatus.Closed)
                         && m.End > new DateTime(2011, 05, 11))
                .OrderByDescending(m => m.End);
            foreach (var meeting in meetingsToDisplay)
            {
                selectList.Add(new SelectListItem { Text = meeting.Number.ToString(), Value = meeting.Id.ToString() });
            }

            return selectList;
        }

        /// <summary>
        /// Populates the list of revisions submitted at the meeting
        /// </summary>
        private void PopulateRevisionsSubmittedAtMeeting()
        {
            if (m_meeting != null)
            {
                var documents = GetRepository<CapabilityTeamDocument>().Get();
                foreach (var document in documents)
                {
                    var publishedRevisions = document.GetPublishedRevisions(m_meeting);
                    m_RevisionsSubmittedDuringMeeting.AddRange(publishedRevisions);
                }
            }
        }

        /// <summary>
        /// Creates a meeting log view model.
        /// If the date already exists, then add the revision to the date.
        /// Else, create a new <see cref="MeetingLogRevisionsForDate"/> 
        /// </summary>
        /// <returns>View-model.</returns>
        private List<MeetingLogRevisionsForDate> BuildMeetingLogViewModel()
        {
            var viewModel = new List<MeetingLogRevisionsForDate>();
            if (m_RevisionsSubmittedDuringMeeting.Any() && m_meeting != null)
            {
                foreach (var revision in m_RevisionsSubmittedDuringMeeting)
                {
                    var existingSubmissionLogDate =
                        viewModel.FirstOrDefault(m => m.DateTime.Date == revision.ApprovedDate.Value.Date);
                    if (existingSubmissionLogDate != null)
                    {
                        existingSubmissionLogDate.Revisions.Add(revision);
                    }
                    else
                    {
                        var newSubmissionLogDate = new MeetingLogRevisionsForDate
                        {
                            DateTime = revision.ApprovedDate.Value, 
                        };
                        newSubmissionLogDate.Revisions.Add(revision);
                        viewModel.Add(newSubmissionLogDate);
                    }
                }
            }

            return viewModel.OrderByDescending(m => m.DateTime.Date).ToList();
        }
    }
}
