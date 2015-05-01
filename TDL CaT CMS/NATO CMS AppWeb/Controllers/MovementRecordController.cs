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
            viewModel.SDChangeProposals = new List<MovementRecordChangeProposalItemViewModel>();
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

            //get change proposals from previous meeting where the last movement in meeting period is not F
            var changeProposals = GetRepository<Movement>()
                .Get(movement => movement.Meeting.Id == previousMeeting.Id)
                .GroupBy(movement => movement.ChangeProposal.Id)
                .Select(eh => eh.OrderByDescending(wuh => wuh.MovedTime)
                .FirstOrDefault())
                .Where(movement => validSectionIds.Contains(movement.Section.Id))
                .Select(movement => movement.ChangeProposal)
                .OrderBy(heh => heh.DocumentNumber);

            var listOfStandards = new List<MovementRecordStandardDocumentViewModel>();
            var listOfMultiDocuments = new List<int>();

            foreach (var changeProposal in changeProposals)
            {
                var lastMovementDate = changeProposal.Movements.Max(i => i.MovedTime);
                var publishedDateOfLastRevision = changeProposal.Revisions.Max(r => r.ApprovedDate);
                var dateOfLastSubmission = changeProposal.CommentSheets.Max(c => c.GetLatestRevision().ApprovedDate);

                // add all the dates so they can be sorted by highest.
                var lastActionDate = new List<DateTime>();
                lastActionDate.Add(lastMovementDate);
                if (publishedDateOfLastRevision != null)
                {
                    lastActionDate.Add((DateTime)publishedDateOfLastRevision);
                }
                if (dateOfLastSubmission != null)
                {
                    lastActionDate.Add((DateTime)dateOfLastSubmission);
                }

                //online voting status...
                var vote = "-";
                var currentSectionId = changeProposal.CurrentSection().Id;
                var votingPeriod = GetRepository<VotingPeriod>().Get(p => p.Meeting.Id == meeting.Id).FirstOrDefault();
                if (votingPeriod != null)
                {
                    var votingHistories = GetRepository<VotingHistory>().Get(h => h.DocumentVoting.Revision.Id == changeProposal.GetLatestRevision().Id);
                    var voteFromOwnerIsE = default(bool);
                    foreach (var votingHistory in votingHistories)
                    {
                        if (votingHistory.Section.Name == "E" && votingHistory.NationId == changeProposal.GetLatestRevision().File.Author.GetParticipatingEntity().Id)
                        {
                            voteFromOwnerIsE = true;
                        }
                        else
                        {
                            vote = votingHistory.Section.Name;
                        }
                    }
                    if (voteFromOwnerIsE)
                    {
                        vote = "E";
                    }
                }
                


                var changeProposalViewModel = new MovementRecordChangeProposalItemViewModel
                {
                    ChangeProposalNumber = changeProposal.DocumentNumber,
                    LastAction = lastActionDate.Max().ToLongDateString(),
                    SectionAtLastMeeting = changeProposal.Movements.First().Section.Name,
                    ChangeProposalTitle = changeProposal.Title,
                    ConfigurationItemName = changeProposal.ConfigurationItem.Name,
                    OnlineVotingStatus = vote,
                    CommentSheets = new List<MovementRecordCommentSheetViewModel>(),
                    LastMovementInMeetingPeriod = changeProposal.Movements.First(c => c.MovedTime == lastMovementDate).Section.Name
                };

                //add comment sheets to change proposal
                foreach (var commentSheet in changeProposal.CommentSheets)
                {
                    changeProposalViewModel.CommentSheets.Add(new MovementRecordCommentSheetViewModel
                    {
                        DocumentFileName = commentSheet.DocumentNumber,
                        DocumentURL = "/Documents/ViewRevision/" + commentSheet.GetLatestRevision().Id
                    });
                }

                //check if multi document
                var group = changeProposal.ChangeProposalGroup as MultiDocumentGroup;
                if (group != null)
                {
                    viewModel.MDChangeProposals.Add(changeProposalViewModel);
                    listOfMultiDocuments.Add(group.Number);
                    changeProposalViewModel.MDNumber = group.Number;
                    //add the other 
                    foreach (var commentSheet in changeProposal.ChangeProposalGroup.CommentSheets)
                    {
                        changeProposalViewModel.CommentSheets.Add(new MovementRecordCommentSheetViewModel
                        {
                            DocumentFileName = commentSheet.DocumentNumber,
                            DocumentURL = "/Documents/ViewRevision/" + commentSheet.GetLatestRevision().Id
                        });
                    }
                }
                else //not a multi document
                {
                    viewModel.SDChangeProposals.Add(changeProposalViewModel);

                    var document = new MovementRecordStandardDocumentViewModel 
                        {
                            Name = changeProposal.ConfigurationItem.Name,
                            CiOrder = changeProposal.ConfigurationItem.CiOrder
                        };
                    if (!listOfStandards.Exists(item=>item.Name == document.Name))
                    {
                        listOfStandards.Add(document);
                    }
                }
            }
            viewModel.documentStandardName = listOfStandards.OrderBy(s => s.CiOrder).ToList();
            listOfMultiDocuments = new HashSet<int>(listOfMultiDocuments).ToList();
            viewModel.MultiDocumentNumbers = listOfMultiDocuments;
            viewModel.MultiDocumentNumbers.Sort(); //sort the multi document numbers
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
