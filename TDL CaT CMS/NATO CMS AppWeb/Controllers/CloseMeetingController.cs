using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class CloseMeetingController : CmsController
    {
        public CloseMeetingController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {

        }

        [HttpGet]
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        [RequireUserInGroup("id", GroupIdSource.MeetingId, Account.Roles.Manager)]
        public ActionResult Close(int id)
        {
            var returnable = default(ActionResult);
            if (!AreAllMeetingActionsClosed(id) || !HasANewMeetingBeenOpened(id))
            {
                var url = "/CloseMeeting/CloseMeeting/" + id;
                returnable = new RedirectResult(url, false);
            }
            else
            {
                var viewModel = new CloseMeetingViewModel
                {
                    Error = new List<string>(),
                    Meeting = GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault(),
                    EndDate = DateTime.Today.ToShortDateString()
                };
                returnable = View(viewModel);
            }
            return returnable;
        }

        /// <summary>
        /// The post back from the meeting closure.
        /// </summary>
        /// <param name="viewModel">Containing the meeting id and the close date for the meetings voting period.</param>
        /// <returns>The same view if the model state is not valid. Success view is it is.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [GroupSideBar("MeetingId", GroupIdSource.MeetingId)]
        [RequireUserInGroup("MeetingId", GroupIdSource.MeetingId, Account.Roles.Manager)]
        public ActionResult Close(CloseMeetingViewModel viewModel)
        {
            viewModel.Error = new List<string>();
            viewModel.Meeting = GetRepository<Meeting>().Get(m => m.Id == viewModel.Id).FirstOrDefault();
            var result = default(ActionResult);

            try
            {
                SetVotingPeriodEndDate(viewModel.Id, viewModel.EndDate);
            }
            catch (InvalidOperationException)
            {
                viewModel.Error.Add("A Voting Period does not exist for the current meeting");
                result = View("Close", viewModel);
            }
            catch (FormatException)
            {
                viewModel.Error.Add("The information provided was not valid");
                result = View("Close", viewModel);
            }
            return result;
        }

        /// <summary>
        /// Sets the End Date of the Meeting Voting Period.
        /// </summary>
        /// <param name="meetingId">The meeting that is being closed.</param>
        /// <param name="endDate">The date to set the Meeting's Voting Period to.</param>
        private void SetVotingPeriodEndDate(int meetingId, string endDate)
        {
            try
            {
                var votingPeriodForMeeting = GetRepository<VotingPeriod>()
                .Get(vp => vp.Meeting.Id == meetingId)
                .First();
                var newEndDate = DateTime.Parse(endDate + " 23:59:59");
                votingPeriodForMeeting.ChangePeriodEnd(newEndDate);
                GetRepository<VotingPeriod>().Save(votingPeriodForMeeting);
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (FormatException)
            {
                throw;
            }

        }

        /// <summary>
        /// Given a Meeting Id, close a meeting.
        /// - Check that all Meeting Actions are closed.
        /// - Check that all active Change Proposals have a Movement Record.
        /// - The Next Meeting has been entered.
        /// </summary>
        /// <param name="id">The meeting to be closed.</param>
        /// <returns>Model containing validation information.</returns>
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        [RequireUserInGroup("id", GroupIdSource.MeetingId, Account.Roles.Manager)]
        public ActionResult CloseMeeting(int id)
        {
            var viewModel = new CloseMeetingViewModel();
            viewModel.Meeting = GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault();
            viewModel.AllReportActionsClosed = AreAllMeetingActionsClosed(id);
            viewModel.ANewMeetingHasBeenOpened = HasANewMeetingBeenOpened(id);
            return View(viewModel);
        }

        /// <summary>
        /// Returns whether all meeting actions are closed for the given meeting
        /// as the meeting cannot be closed unless all Record of Meeting Actions have been discussed.
        /// </summary>
        /// <param name="id">The Id of the meeting to return Report Meeting Actions for.</param>
        /// <returns>True if all the Report Actions are closed.</returns>
        private bool AreAllMeetingActionsClosed(int id)
        {
            var result = true;
            var reportActions = GetRepository<ReportAction>()
                .Get(r => r.ReportAgendaItem.Report_Section_Header.Report.Meeting.Id == id)
                .Select(a => a.IsDeleted);
            var reportActionItems = GetRepository<MeetingActionItem>()
                .Get(r => r.Meeting.Id == id)
                .Where(r => r.Status == "NotDiscussed");
            if (reportActions.Contains(false) || reportActionItems.Count() > uint.MinValue)
            {
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Checks (for the given meeting group) to see whether there is a meeting that is newer than the current meeting, if so
        /// then return true.
        /// </summary>
        /// <param name="id">The Id of the meeting to check against (the meeting that is going to be closed).</param>
        /// <returns>True for a newer meeting being in existence.</returns>
        private bool HasANewMeetingBeenOpened(int id)
        {
            var newMeetingExists = default(bool);
            var group = GetRepository<Meeting>()
                .Get(m => m.Id == id).Select(m => m.Group).FirstOrDefault();
            var currentMeeting = GetRepository<Meeting>()
                .Get(m => m.Id == id).FirstOrDefault();
            var currentMeetingEndDate = currentMeeting.End;
            var meetingsNewerThatCurrent = GetRepository<Meeting>()
                .Get(m => m.Start >= currentMeetingEndDate && m.Group.Id == group.Id);
            if (meetingsNewerThatCurrent.Count() > uint.MinValue)
            {
                newMeetingExists = true;
            }
            return newMeetingExists;
        }
    }
}