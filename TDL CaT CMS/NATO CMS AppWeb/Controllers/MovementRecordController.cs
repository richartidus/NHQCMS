using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class MovementRecordController : CmsController
    {
        public MovementRecordController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {

        }

        /// <summary>
        /// If no Meeting Id is supplied to the Index route, then the user is redirected to the latest meeting.
        /// </summary>
        /// <param name="id">Meeting Id.</param>
        /// <returns>Returns the Movement Record for the given meeting via the <see cref="MovementRecord"/> action.</returns>
        public ActionResult Index()
        {
            var meetings = GetRepository<Meeting>()
                .Get();
            var latestMeetingDate = meetings
                .Select(m => m.Start)
                .Max();
            var MeetingId = meetings
                .Where(m => m.Start == latestMeetingDate)
                .Select(m => m.Id)
                .FirstOrDefault();
            return RedirectToAction("MovementRecord", new { id = MeetingId });
        }

        [RequireUserInGroupWithRoleFromMeetingAttribute("id", Account.Roles.Manager)]
        [GroupSideBar("id", GroupSource.MeetingId)]
        public ActionResult MovementRecord(int id)
        {
            var viewModel = PopulateViewModel(id);
            return View(viewModel);
        }

        /// <summary>
        /// Contains the model for the Movement Record.
        /// </summary>
        /// <param name="id">Meeting Id related to the Movement Record to be returned.</param>
        /// <returns>Movement Record View Model.</returns>
        private MovementRecordViewModel PopulateViewModel(int id)
        {
            var meeting = GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault();
            var minimumMeetingDate = new DateTime(2012, 1, 1);
            var viewModel = new MovementRecordViewModel();
            viewModel.MDChangeProposals = new List<MovementRecordChangeProposalItemViewModel>();
            viewModel.Meetings = GetMeetingsSinceGivenTime(minimumMeetingDate);
            viewModel.CurrentMeetingId = id;
            viewModel.DocumentTitle = NumberOrdinal.Ordinal(meeting.Number) + " " + meeting.Group.Name + " Meeting DLCP Movement Record";
            GetPreviousMeeting(meeting);
            PopulateMovementRecord(viewModel, GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault());
            return viewModel;
        }

        private void PopulateMovementRecord(MovementRecordViewModel viewModel, Meeting meeting)
        {
            var previousMeeting = GetPreviousMeeting(meeting);

            var validSectionIds = GetRepository<Section>()
                .Get(s => s.Name == "B" || s.Name == "C" || s.Name == "D" || s.Name == "E" || s.Name == "H")
                .Select(s=>s.Id);


            var changeProposals = GetRepository<Movement>()
                .Get(movement => movement.Meeting.Id == previousMeeting.Id)
                .GroupBy(movement => movement.ChangeProposal.Id)
                .Select(eh=>eh.OrderByDescending(wuh=>wuh.MovedTime)
                .FirstOrDefault())
                .Where(movement=>validSectionIds.Contains(movement.Section.Id))
                .Select(movement=>movement.ChangeProposal)
                .OrderBy(heh => heh.DocumentNumber);



            foreach (var changeProposal in changeProposals)
            {
                var cpno = changeProposal.DocumentNumber;
                var sectionAtLastMeeting = changeProposal.CurrentSection();
                var changeProposalTitle = changeProposal.Title;
                var commentSheets = changeProposal.CommentSheets;

                var cp = new MovementRecordChangeProposalItemViewModel
                {
                    ChangeProposalNumber = cpno,
                    SectionAtLastMeeting = sectionAtLastMeeting.Name,
                    ChangeProposalTitle = changeProposalTitle,
                    CommentSheets = new List<MovementRecordCommentSheetViewModel>()
                };

                foreach (var commentSheet in commentSheets)
                {
                    cp.CommentSheets.Add(new MovementRecordCommentSheetViewModel
                    {
                        DocumentFileName = commentSheet.DocumentNumber
                    });
                }
                viewModel.MDChangeProposals.Add(cp);
            }
        }

        /// <summary>
        /// Generates the meeting numbers.
        /// </summary>
        /// <param name="minimumMeetingDate">Date of the oldest meeting to be returned.</param>
        /// <returns>List of meetings since a given date/time.</returns>
        private SelectList GetMeetingsSinceGivenTime(DateTime minimumMeetingDate)
        {
            var meetings = new SelectList(GetRepository<Meeting>()
                .Get()
                .Where(m => m.Start > minimumMeetingDate)
                .OrderByDescending(m => m.Number), "Id", "Number");
            return meetings;
        }

        /// <summary>
        /// Given a meeting, return the previous meeting.
        /// </summary>
        /// <param name="meeting">The meeting to find the previous meeting from.</param>
        /// <returns>The previous meeting to the given meeting.</returns>
        private Meeting GetPreviousMeeting(Meeting meeting)
        {
            var previousMeeting = GetRepository<Meeting>()
                .Get(m => m.Start < meeting.Start)
                .OrderByDescending(x => x.Start)
                .First();
            return previousMeeting;
        }
    }
}