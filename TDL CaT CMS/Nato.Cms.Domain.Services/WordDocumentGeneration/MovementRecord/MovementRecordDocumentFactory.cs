using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord.Models;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord
{
    public class MovementRecordDocumentFactory
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="MovementRecordDocumentFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public MovementRecordDocumentFactory(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Generates a standard AI Status word document
        /// </summary>
        /// <returns></returns>
        public MovementRecordWordDocument GenerateStandardWordDocument(
            XDocument movementRecordReportXml,
            Group group,
            string releasability,
            bool withLinks)
        {
            string fileName = DetermineWordFileName(movementRecordReportXml, group);
            WordprocessingDocumentFacade document = new WordprocessingDocumentFacade();
            IMovementRecordSubmissionWriter subWriter =
                new StandardMovementRecordSubmissionWriter(movementRecordReportXml);
            IMovementRecordDLCPWriter dlcpWriter = new StandardMovementRecordDLCPWriter(movementRecordReportXml);
            MovementRecordDocumentBodyWriter bodyWriter = new MovementRecordDocumentBodyWriter(subWriter, dlcpWriter);
            MovementRecordWordDocument returnDocument = new MovementRecordWordDocument(
                fileName,
                releasability,
                document,
                bodyWriter);
            returnDocument.WriteMovementRecord(movementRecordReportXml, _unitOfWork, withLinks);
            return returnDocument;
        }

        /// <summary>
        /// Determines what the file name should be based on the xml report supplied
        /// </summary>
        /// <param name="movementRecordReportXml"></param>
        /// <returns></returns>
        private static string DetermineWordFileName(XDocument movementRecordReportXml, Group group)
        {
            string fileName = "{0} " + group.Name + " Meeting Change Proposal Movement Record";

            var rootElement = movementRecordReportXml.Root;

            string meetingNumberFromDocument = rootElement.Attribute("MeetingNumber").Value;

            string meetingNumberWithSuperScript;
            int meetingNumber = 0;
            if (int.TryParse(meetingNumberFromDocument, out meetingNumber))
            {
                meetingNumberWithSuperScript = NumberOrdinal.Ordinal(meetingNumber);
            }
            else
            {
                meetingNumberWithSuperScript = meetingNumberFromDocument;
            }

            return string.Format(fileName, meetingNumberWithSuperScript);
        }

        /// <summary>
        /// Internal so that the .zip file builder can call this from within its controller.
        /// </summary>
        /// <param name="meetingId"></param>
        /// <returns></returns>
        public MovementRecordWordDocument GenerateMovementRecordWordDocument(int meetingId, bool withLinks = false)
        {
            var meeting = _unitOfWork.GetRepository<Meeting>().Get(m => m.Id == meetingId).FirstOrDefault();
            var group = meeting.Group;
            var movementRecordViewModel = PopulateViewModel(meetingId);
            var movementRecordXml = WriteMovementRecordWordDocument(movementRecordViewModel, meeting);
            var wordDoc = GenerateStandardWordDocument(
                movementRecordXml,
                group,
                meeting.Releasability.DisplayName,
                withLinks);
            return wordDoc;
        }

        private XDocument WriteMovementRecordWordDocument(MovementRecordViewModel movementRecord, Meeting meeting)
        {
            XDocument returnDocument = new XDocument();
            XElement movementRecordElement = new XElement("MovementRecord");
            movementRecordElement.SetAttributeValue("MeetingID", movementRecord.CurrentMeetingId);
            movementRecordElement.SetAttributeValue(
                "MeetingNumber",
                _unitOfWork.GetRepository<Meeting>().Get(m => m.Id == movementRecord.CurrentMeetingId).FirstOrDefault().Number);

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
        /// Returns a populated view-model for the Movement Record.
        /// </summary>
        /// <param name="id">Meeting Id related to the Movement Record to be returned.</param>
        /// <returns>Movement Record view-model.</returns>
        public MovementRecordViewModel PopulateViewModel(int id)
        {
            var meeting = _unitOfWork.GetRepository<Meeting>().Get(id);
            var meetingListHelper = new MeetingListHelper();
            var viewModel = new MovementRecordViewModel
            {
                Meeting = meeting,
                Meetings = meetingListHelper.GetListOfNewMeetingsForGroup(meeting.Group),
                CurrentMeetingId = id,
                DocumentTitle = NumberOrdinal.Ordinal(meeting.Number) + " " + meeting.Group.Name +
                                " Meeting Change Proposal Movement Record"
            };
            PopulateMovementRecord(viewModel, _unitOfWork.GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault());

            return viewModel;
        }

        private void PopulateMovementRecord(MovementRecordViewModel viewModel, Meeting meeting)
        {
            var previousMeeting = meeting.PreviousMeeting;

            var changeProposals = GetChangeProposalsForMovementRecord(meeting)
                .OrderBy(cp => cp.DocumentNumber);

            var meetingVotingPeriod =
                _unitOfWork.GetRepository<VotingPeriod>().Get(p => p.Meeting.Id == meeting.Id).FirstOrDefault();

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
        public IEnumerable<ChangeProposal> GetChangeProposalsForMovementRecord(Meeting meeting)
        {
            var previousMeeting = meeting.PreviousMeeting;

            var changeProposalsOfInterest = _unitOfWork.GetRepository<ChangeProposal>()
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
                    {
                        var previousMeetingMovement = GetLastSectionMovementAtMeetingForChangeProposal(cp, previousMeeting);
                        return previousMeetingMovement == null ||
                            previousMeetingMovement.Section.VoteFrom ||
                            previousMeetingMovement.Section.Name == "H";
                    });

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
                var changeProposalLatestRevisionId = proposal.GetLatestPublishedRevision().Id;
                var castVotes =
                    _unitOfWork.GetRepository<VotingHistory>()
                        .Get(
                            h =>
                                h.RevisionVotingPeriodLink.Revision.Id == changeProposalLatestRevisionId &&
                                h.RevisionVotingPeriodLink.VotingPeriod.Id == votingPeriod.Id);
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
            var sectionW = _unitOfWork.GetRepository<Section>().Get(section => section.Name == "W").FirstOrDefault();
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
            var sectionW = _unitOfWork.GetRepository<Section>().Get(section => section.Name == "W").FirstOrDefault();

            return votes.Any(vote => vote.VotingEntityId == originator.Id && vote.SectionId == sectionW.Id);
        }

        /// <summary>
        /// Determines the last section <see cref="Movement"/> for a <see cref="ChangeProposal"/> at a particular <see cref="Meeting"/>.
        /// </summary>
        /// <param name="changeProposal">The <see cref="ChangeProposal"/> to lookup.</param>
        /// <param name="meeting">The <see cref="Meeting"/> to lookup.</param>
        /// <returns>The last section <see cref="Movement"/> for a <see cref="ChangeProposal"/> at a particular <see cref="Meeting"/>.</returns>
        private Movement GetLastSectionMovementAtMeetingForChangeProposal(ChangeProposal changeProposal, Meeting meeting)
        {
            var lastMovement = default(Movement);

            // Ensure we have a valid meeting.
            if (meeting != null)
            {
                // Fetch the movements that have occurred before the meeting end date, order by moved time/section ordering then return the first.
                lastMovement = changeProposal.Movements
                    .Where(movement => movement.Meeting.End <= meeting.End)
                    .OrderByDescending(m => m.MovedTime)
                    .ThenByDescending(m => m.Section.MovementOrder)
                    .FirstOrDefault();
            }

            return lastMovement;
        }

    }
}
