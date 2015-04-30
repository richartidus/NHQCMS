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
            viewModel.Meetings = GetMeetingsSinceGivenTime(minimumMeetingDate);
            viewModel.CurrentMeetingId = id;
            viewModel.DocumentTitle = NumberOrdinal.Ordinal(meeting.Number) + " " + meeting.Group.Name + " Meeting DLCP Movement Record";
            PopulateMovementRecord(viewModel, GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault());
            return viewModel;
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

        private void PopulateMovementRecord(MovementRecordViewModel viewModel, Meeting meeting)
        {
            // Get all the Movement Records for the given meeting...
            var movementRecords = GetRepository<Movement>().Get(mr => mr.MeetingId == meeting.Id);
            viewModel.ChangeProposals = new List<MovementRecordChangeProposalItemViewModel>();
            // Get all the unique configuration item names.
            var listOfConfigurationItems = new List<string>();

            // Get all the Change Proposals for each of the movement records.
            foreach (var movement in movementRecords)
            {
                // Check if the document is a single link or a multi-link.
                var isSingleLink = default(bool);
                if (movement.ChangeProposal.ChangeProposalGroup == null)
                {
                    isSingleLink = true;
                };

                var currentMeetingDate = movement.Meeting.Start;
                var previousMeetings = GetRepository<Meeting>()
                    .Get()
                    .Where(m => m.Start < currentMeetingDate);

                var date = previousMeetings.Max(m => m.Start);

                var previousMeeting = previousMeetings.Where(pm => pm.Start == date).FirstOrDefault();

                var sectionAtLastMeeting = GetRepository<Movement>()
                    .Get(mr => mr.MeetingId == previousMeeting.Id)
                    .FirstOrDefault();

                var changeProposalNumber = movement.ChangeProposal.GetPublishedRevisions(meeting);


                if (changeProposalNumber.Count() > uint.MinValue)
                {

                    if (movement.ChangeProposal.GetLatestRevision().File.Name != null)
                    {
                        if ("ATDLP-5.11 (STANAG 5511)" == movement.ChangeProposal.ConfigurationItem.Name)
                        {
                            listOfConfigurationItems.Add(movement.ChangeProposal.ConfigurationItem.Name);
                        }
                        else
                        {
                            listOfConfigurationItems.Add(movement.ChangeProposal.ConfigurationItem.Name);
                        }
                    }

                    var changeProposal = new MovementRecordChangeProposalItemViewModel
                        {
                            CommentSheets = new List<MovementRecordCommentSheetViewModel>(),
                            IsSingleLink = isSingleLink,
                            ConfigurationItemName = movement.ChangeProposal.ConfigurationItem.Name,
                            ChangeProposalNumber = changeProposalNumber.First().RevisionNumberName,
                            SectionAtLastMeeting = sectionAtLastMeeting.Section.Name,
                            LastAction = movement.ChangeProposal.GetLatestRevision().File.UploadedDate.ToLongDateString(),
                            ChangeProposalTitle = movement.ChangeProposal.GetLatestRevision().File.Name,
                            OnlineVotingStatus = movement.Section.Name,
                            LastMovementInMeetingPeriod = "-"
                        };

                    foreach (var commentSheet in movement.ChangeProposal.CommentSheets)
                    {
                        changeProposal.CommentSheets.Add
                            (new MovementRecordCommentSheetViewModel
                            {
                                DocumentFileName = commentSheet.GetLatestRevision().File.Name,
                                DocumentURL = commentSheet.GetLatestRevision().Id.ToString()
                            });
                    }
                    viewModel.ChangeProposals.Add(changeProposal);
                }

            }
            var unique_items = new HashSet<string>(listOfConfigurationItems);
            viewModel.UniqueConfigurationItems = new List<string>();

            foreach (var uniqueConfigurationItems in unique_items)
            {
                viewModel.UniqueConfigurationItems.Add(uniqueConfigurationItems);
            }
        }
    }
}