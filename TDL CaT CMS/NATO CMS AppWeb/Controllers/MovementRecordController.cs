using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Xml.Linq;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Services.WordDocumentGeneration;
using Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Controllers
{
    public class MovementRecordController : CmsController
    {
        public MovementRecordController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IMembershipService membershipService,
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
        }

        /// <summary>
        /// If no Meeting Id is supplied to the Index route, then the user is redirected to the latest meeting.
        /// </summary>
        /// <param name="id">Group Id.</param>
        /// <returns>Returns the Movement Record for the given meeting via the <see cref="MovementRecord"/> action.</returns>
        /// <param name="groupId">The group Id to filter for.</param>
        [RequireGroupPermission(Permission.DocumentsViewChangeProposalMovementRecord, "groupId")]
        public ActionResult Index(int groupId)
        {
            var helper = new MeetingSelectListHelper(UnitOfWork);
            var newestMeetingForGroup = helper.GetMeetingsAfterCutOffDate()
                .Where(m => m.Group.Id == groupId).Select(m => m.Start).Max();

            var meetingId = helper
                .GetMeetingsAfterCutOffDate()
                .Where(m => m.Group.Id == groupId)
                .FirstOrDefault(m => m.Start == newestMeetingForGroup).Id;
            return RedirectToAction("MovementRecord", new { id = meetingId });
        }

        [RequireGroupPermission(Permission.DocumentsViewChangeProposalMovementRecord, "id", GroupIdSource.MeetingId)]
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        [EnforceManageMeetingReleasability("id")]
        public ActionResult MovementRecord(int id)
        {
            var viewModel = PopulateViewModel(id);
            return View(viewModel);
        }

        [RequireGroupPermission(Permission.DocumentsViewChangeProposalMovementRecord, "id", GroupIdSource.MeetingId)]
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        [EnforceManageMeetingReleasability("id")]
        public ActionResult MovementRecordWordDocument(int id, bool withLinks = false)
        {
            var wordDoc = GenerateMovementRecordWordDocument(id, withLinks);

            return new FileStreamResult(
                wordDoc.GetStream(),
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
            {
                FileDownloadName = wordDoc.DocumentName + ".docx"
            };
        }

        /// <summary>
        /// Internal so that the .zip file builder can call this from within its controller.
        /// </summary>
        /// <param name="meetingId"></param>
        /// <returns></returns>
        internal MovementRecordWordDocument GenerateMovementRecordWordDocument(int meetingId, bool withLinks = false)
        {
            var meeting = GetRepository<Meeting>().Get(m => m.Id == meetingId).FirstOrDefault();
            var group = meeting.Group;
            var movementRecordViewModel = PopulateViewModel(meetingId);
            var movementRecordXml = WriteMovementRecordWordDocument(movementRecordViewModel, meeting);
            var wordDoc = MovementRecordDocumentFactory.GenerateStandardWordDocument(
                movementRecordXml,
                group,
                GetReleasability(meetingId),
                UnitOfWork,
                withLinks);
            return wordDoc;
        }

        private string GetReleasability(int meetingId)
        {
            var returnValue = default(string);

            var agendaReleasability = GetRepository<AgendaReleasability>().Get()
                .FirstOrDefault(ar => ar.Meeting.Id == meetingId);

            if (agendaReleasability == null)
            {
                returnValue = "NATO Only";
            }
            else
            {
                returnValue = agendaReleasability.Releasability.DisplayName;
            }

            return returnValue;
        }

        private XDocument WriteMovementRecordWordDocument(MovementRecordViewModel movementRecord, Meeting meeting)
        {
            XDocument returnDocument = new XDocument();
            XElement movementRecordElement = new XElement("MovementRecord");
            movementRecordElement.SetAttributeValue("MeetingID", movementRecord.CurrentMeetingId);
            movementRecordElement.SetAttributeValue(
                "MeetingNumber",
                GetRepository<Meeting>().Get(m => m.Id == movementRecord.CurrentMeetingId).FirstOrDefault().Number);

            // process single documents
            foreach (
                var configurationItem in
                    movementRecord.SingleDocumentChangeProposals.Select(cp => cp.ChangeProposal.ConfigurationItem)
                        .Distinct()
                        .OrderBy(ci => ci.CiOrder)
                        .ToList())
            {
                var singleDocumentChangeProposal = new XElement(
                    "SingleDocument",
                    new XElement("DocumentStandardName", configurationItem.Name));

                foreach (
                    var singleDocument in
                        movementRecord.SingleDocumentChangeProposals.Where(
                            cp => cp.ChangeProposal.ConfigurationItem.Id == configurationItem.Id)
                            .OrderBy(cp => cp.ChangeProposal.Number))
                {
                    var cpRevision = singleDocument.ChangeProposal.GetLatestRevisionAvailableAtMeeting(meeting);
                    var changeProposal = new XElement(
                        "ChangeProposal",
                        new XElement("ChangeProposalNumber", cpRevision.DocumentNumberForRevision),
                        new XElement("SubmittedAt", cpRevision.Meeting.Id),
                        new XElement("SectionAtLastMeeting", singleDocument.SectionAtLastMeeting),
                        new XElement("LastAction", singleDocument.LastAction),
                        new XElement("ChangeProposalTitle", singleDocument.ChangeProposal.Title),
                        new XElement("OnlineVotingStatus", singleDocument.OnlineVotingStatus),
                        new XElement("LastMovementInMeetingPeriod", singleDocument.LastMovementInMeetingPeriod),
                        new XElement("ConfigurationItemName", singleDocument.ChangeProposal.ConfigurationItem.Name),
                        new XElement("Id", cpRevision.Id));
                    AddCommentSheetsToElement(singleDocument.ChangeProposal.CommentSheets, meeting, changeProposal);
                    singleDocumentChangeProposal.Add(changeProposal);
                }

                movementRecordElement.Add(singleDocumentChangeProposal);
            }

            // process multi-document
            foreach (
                var multiDocument in
                    movementRecord.MultiDocumentGroups.OrderBy(md => md.MultiDocumentGroup.Number).ToList())
            {
                var multiDocumentChangeProposal = new XElement(
                    "MultiDocument",
                    new XElement("MultiLinkNumber", multiDocument.MultiDocumentGroup.Number));

                foreach (
                    var mdChangeProposal in
                        multiDocument.ChangeProposals.OrderBy(cp => cp.ChangeProposal.Number).ToList())
                {
                    var cpRevision = mdChangeProposal.ChangeProposal.GetLatestRevisionAvailableAtMeeting(meeting);
                    var changeProposal = new XElement(
                        "ChangeProposal",
                        new XElement("ChangeProposalNumber", cpRevision.DocumentNumberForRevision),
                        new XElement("SectionAtLastMeeting", mdChangeProposal.SectionAtLastMeeting),
                        new XElement("LastAction", mdChangeProposal.LastAction),
                        new XElement("ChangeProposalTitle", mdChangeProposal.ChangeProposal.Title),
                        new XElement("OnlineVotingStatus", mdChangeProposal.OnlineVotingStatus),
                        new XElement("LastMovementInMeetingPeriod", mdChangeProposal.LastMovementInMeetingPeriod),
                        new XElement("ConfigurationItemName", mdChangeProposal.ChangeProposal.ConfigurationItem.Name),
                        new XElement("MultiDocumentNumber", mdChangeProposal.ChangeProposal.ChangeProposalGroup.Number),
                        new XElement("Id", cpRevision.Id));

                    AddCommentSheetsToElement(mdChangeProposal.ChangeProposal.CommentSheets, meeting, changeProposal);
                    multiDocumentChangeProposal.Add(changeProposal);
                }

                AddCommentSheetsToElement(
                    multiDocument.MultiDocumentGroup.CommentSheets,
                    meeting,
                    multiDocumentChangeProposal);
                movementRecordElement.Add(multiDocumentChangeProposal);
            }

            returnDocument.Add(movementRecordElement);

            return returnDocument;
        }

        /// <summary>
        /// Adds comment sheet elements to the provided xml element
        /// </summary>
        /// <param name="commentSheets">Comment sheets to add</param>
        /// <param name="meeting">Meeting the xml is being produced in context with</param>
        /// <param name="element">Element to add comment sheet xml to </param>
        private void AddCommentSheetsToElement(
            IEnumerable<CommentSheet> commentSheets,
            Meeting meeting,
            XElement element)
        {
            foreach (var commentSheet in commentSheets)
            {
                var revision = commentSheet.GetLatestRevisionAvailableAtMeeting(meeting);
                if (revision != null)
                {
                    element.Add(
                        new XElement(
                            "CommentSheet",
                            new XElement("DocumentNumber", revision.DocumentNumberForRevision),
                            new XAttribute("RevisionId", revision.Id),
                            new XElement(
                                "MeetingSubmitted",
                                new XAttribute("MeetingId", revision.Meeting.Id),
                                new XElement("Number", revision.Meeting.Number)),
                            new XElement("Originator", revision.Document.Originator.Abbreviation)));
                }
            }
        }

        /// <summary>
        /// Contains the model for the Movement Record.
        /// </summary>
        /// <param name="id">Meeting Id related to the Movement Record to be returned.</param>
        /// <returns>Movement Record View Model.</returns>
        private MovementRecordViewModel PopulateViewModel(int id)
        {
            var meeting = GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault();
            var filterDate = new DateTime(2011, 10, 16);
            var viewModel = new MovementRecordViewModel()
            {
                Meeting = meeting
            };

            viewModel.Meetings = GetMeetingsSinceGivenTimeForGroup(meeting.Group.Id);
            viewModel.CurrentMeetingId = id;
            viewModel.DocumentTitle = NumberOrdinal.Ordinal(meeting.Number) + " " + meeting.Group.Name +
                                      " Meeting Change Proposal Movement Record";

            PopulateMovementRecord(viewModel, GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault());
            return viewModel;
        }

        private void PopulateMovementRecord(MovementRecordViewModel viewModel, Meeting meeting)
        {
            var previousMeeting = GetPreviousMeeting(meeting);

            var changeProposals = GetChangeProposalsForMovementRecord(meeting)
                .OrderBy(cp => cp.DocumentNumber);

            var meetingVotingPeriod =
                GetRepository<VotingPeriod>().Get(p => p.Meeting.Id == meeting.Id).FirstOrDefault();

            foreach (var changeProposal in changeProposals)
            {
                var lastActionDate = LastActionDate(changeProposal, meeting);

                // on line voting status...
                var votingResult = GetVotingResultForVotingPeriod(changeProposal, meetingVotingPeriod);

                var sectionAtLastMeeting = GetLastSectionMovementAtMeetingForChangeProposal(
                    changeProposal,
                    previousMeeting);
                var sectionAtEndOfMeeting = GetLastMovementDuringPhysicalMeeting(meeting, changeProposal);

                var changeProposalViewModel = new MovementRecordChangeProposalItemViewModel
                {
                    ChangeProposal = changeProposal,
                    LastAction = lastActionDate.ToString("dd-MMM-yyyy"),
                    SectionAtLastMeeting = sectionAtLastMeeting != null ? sectionAtLastMeeting.Section.Name : "-",
                    OnlineVotingStatus = votingResult != null ? votingResult.Name : "-",
                    LastMovementInMeetingPeriod =
                        sectionAtEndOfMeeting != null ? sectionAtEndOfMeeting.Section.Name : "-",
                };

                if (changeProposal.IsMultiDocumentChangeProposal)
                {
                    var existingMdGroup = viewModel.MultiDocumentGroups.FirstOrDefault(
                        mdGroup => mdGroup.MultiDocumentGroup.Number == changeProposal.ChangeProposalGroup.Number);

                    if (existingMdGroup != null)
                    {
                        existingMdGroup.ChangeProposals.Add(changeProposalViewModel);
                    }
                    else
                    {
                        // create new MD group
                        var mdGroup = new MovementRecordMultiDocumentGroupViewModel()
                        {
                            MultiDocumentGroup = changeProposal.ChangeProposalGroup as MultiDocumentGroup,
                        };

                        mdGroup.ChangeProposals.Add(changeProposalViewModel);
                        viewModel.MultiDocumentGroups.Add(mdGroup);
                    }
                }
                else
                {
                    // not a multi document
                    viewModel.SingleDocumentChangeProposals.Add(changeProposalViewModel);
                }
            }
        }

        /// <summary>
        /// Gets the last movement made during the physical meeting.
        /// </summary>
        /// <param name="meeting"></param>
        /// <param name="changeProposal"></param>
        /// <returns></returns>
        private Movement GetLastMovementDuringPhysicalMeeting(Meeting meeting, ChangeProposal changeProposal)
        {
            var lastMovementAtPhysicalMeeting = default(Movement);

            var lastMovementAtMeeting = GetLastSectionMovementAtMeetingForChangeProposal(changeProposal, meeting);
            bool lastMovementWasMadeAtPhysicalMeeting = lastMovementAtMeeting.MovedTime >= meeting.Start;

            if (lastMovementWasMadeAtPhysicalMeeting)
            {
                lastMovementAtPhysicalMeeting = lastMovementAtMeeting;
            }

            return lastMovementAtPhysicalMeeting;
        }

        /// <summary>
        /// Determines the date of last action for the change proposal
        /// </summary>
        /// <param name="changeProposal">Change Proposal</param>
        /// <param name="meeting">Meeting the movement record is for</param>
        /// <returns></returns>
        private DateTime LastActionDate(ChangeProposal changeProposal, Meeting meeting)
        {
            var lastActionDate = new List<DateTime>();

            var lastMovementDate = GetLastSectionMovementAtMeetingForChangeProposal(changeProposal, meeting).MovedTime;
            lastActionDate.Add(lastMovementDate);

            var publishedDateOfLastRevision = changeProposal.GetLatestRevisionAvailableAtMeeting(meeting).ApprovedDate;
            if (publishedDateOfLastRevision != null)
            {
                lastActionDate.Add((DateTime)publishedDateOfLastRevision);
            }

            lastActionDate.AddRange(
                from commentSheet in changeProposal.CommentSheets
                select commentSheet.GetLatestRevisionAvailableAtMeeting(meeting)
                into commentSheetRevisionAtMeeting
                where commentSheetRevisionAtMeeting != null && commentSheetRevisionAtMeeting.ApprovedDate != null
                select commentSheetRevisionAtMeeting.ApprovedDate.Value);

            return lastActionDate.Max();
        }

        /// <summary>
        /// Gets the change proposals for the movement record.
        /// </summary>
        /// <param name="meeting">Meeting that movement record is for</param>
        /// <returns>Change proposals for movement record</returns>
        internal IEnumerable<ChangeProposal> GetChangeProposalsForMovementRecord(Meeting meeting)
        {
            var previousMeeting = GetPreviousMeeting(meeting);

            var changeProposalsOfInterest = GetRepository<ChangeProposal>()
                .Get(
                    cp => cp.Revisions.FirstOrDefault().Meeting.Group.Id == meeting.Group.Id &&
                          cp.Revisions.Any(
                              revision =>
                                  revision.Status == RevisionStatus.Approved && revision.ApprovedDate <= meeting.End) &&
                          cp.Movements.Where(m => m.Meeting.End <= meeting.End)
                              .OrderByDescending(m => m.MovedTime)
                              .ThenByDescending(m => m.Section.MovementOrder)
                              .FirstOrDefault()
                              .Section.AllowVote);

            var changeProposalsForMovementRecord =
                changeProposalsOfInterest.Where(
                    cp =>
                        GetLastSectionMovementAtMeetingForChangeProposal(cp, previousMeeting) == null ||
                        GetLastSectionMovementAtMeetingForChangeProposal(cp, previousMeeting).Section.VoteFrom);

            return changeProposalsForMovementRecord;
        }

        /// <summary>
        /// Determines the result of a change proposal at a given meeting
        /// </summary>
        /// <param name="proposal"></param>
        /// <param name="votingPeriod"></param>
        /// <returns></returns>
        private Section GetVotingResultForVotingPeriod(ChangeProposal proposal, VotingPeriod votingPeriod)
        {
            var result = default(Section);

            if (votingPeriod != null)
            {
                var changeProposalLatestRevisionId = proposal.GetLatestRevision().Id;
                var castVotes =
                    GetRepository<VotingHistory>()
                        .Get(
                            h =>
                                h.DocumentVoting.Revision.Id == changeProposalLatestRevisionId &&
                                h.DocumentVoting.VotingPeriodId == votingPeriod.Id);
                result = GetResultFromVotes(castVotes, proposal.Originator);
            }

            return result;
        }

        /// <summary>
        /// Helper method to determine
        /// </summary>
        /// <param name="castVotes"></param>
        /// <returns></returns>
        private Section GetResultFromVotes(IEnumerable<VotingHistory> castVotes, DocumentOwner originator)
        {
            var sectionW = GetRepository<Section>().Get(section => section.Name == "W").FirstOrDefault();
            Section result;

            if (OriginatorVotedToWithdraw(castVotes, originator))
            {
                result = sectionW;
            }
            else
            {
                result =
                    castVotes.Where(v => v.Section.MovementOrder == castVotes.Min(vote => vote.Section.MovementOrder))
                        .Select(vote => vote.Section)
                        .FirstOrDefault();
            }

            return result;
        }

        /// <summary>
        /// Determines whether the originator of a document voted to withdraw it
        /// </summary>
        /// <param name="votes">Votes to check for originator vote for</param>
        /// <param name="originator">The originator</param>
        /// <returns>Result of the query</returns>
        private bool OriginatorVotedToWithdraw(IEnumerable<VotingHistory> votes, DocumentOwner originator)
        {
            var sectionW = GetRepository<Section>().Get(section => section.Name == "W").FirstOrDefault();

            return votes.Any(vote => vote.NationId == originator.Id && vote.SectionId == sectionW.Id);
        }

        /// <summary>
        /// Determines what the last section a cp was in at a meeting
        /// </summary>
        /// <param name="changeProposal"></param>
        /// <param name="meeting"></param>
        /// <returns></returns>
        private Movement GetLastSectionMovementAtMeetingForChangeProposal(
            ChangeProposal changeProposal,
            Meeting meeting)
        {
            var movements = changeProposal.Movements.Where(m => m.Meeting.End <= meeting.End);

            return GetLastSectionMovementFromMovements(movements);
        }

        /// <summary>
        /// Determines the last section movement in a list of section movements
        /// </summary>
        /// <param name="movements">Movements to select from</param>
        /// <returns></returns>
        private Movement GetLastSectionMovementFromMovements(IEnumerable<Movement> movements)
        {
            return movements.OrderByDescending(m => m.MovedTime)
                .ThenByDescending(m => m.Section.MovementOrder)
                .FirstOrDefault();
        }

        /// <summary>
        /// Returns a select list of the meetings associated with a group, since the point at which meetings
        /// are now counted.
        /// </summary>
        /// <param name="groupId">Id of the <see cref="Group"/>that the meetings should be retrieved for.</param>
        /// <returns>List of meetings since a given date/time.</returns>
        /// <remarks>For the exact time that meetings are now counted from,
        /// see <see cref="MeetingSelectListHelper._meetingDateTimeCutoff"/>.</remarks>
        private SelectList GetMeetingsSinceGivenTimeForGroup(int groupId)
        {
            var meetingListHelper = new MeetingSelectListHelper(UnitOfWork);
            var meetings = meetingListHelper.GetMeetingsAfterCutOffDate()
                .Where(meeting => meeting.GroupId == groupId);
            var meetingsSelectList = new SelectList(
                meetings,
                "Id",
                "Number");

            return meetingsSelectList;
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
