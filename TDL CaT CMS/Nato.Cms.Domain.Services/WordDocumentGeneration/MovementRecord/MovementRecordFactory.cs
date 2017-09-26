using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord.Models;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord
{
    /// <summary>
    /// Generates a <see cref="MovementRecordModel"/> for a <see cref="Meeting"/>.
    /// </summary>
    public class MovementRecordFactory
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="MovementRecordFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public MovementRecordFactory(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Returns a populated <see cref="MovementRecordModel"/>.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> related to the Movement Record to be returned.</param>
        /// <returns>The populated <see cref="MovementRecordModel"/>.</returns>
        public MovementRecordModel GenerateModel(Meeting meeting)
        {
            var model = new MovementRecordModel(meeting);

            // Fetch the voting period for the meeting.
            var meetingVotingPeriod = _unitOfWork.GetRepository<VotingPeriod>()
                .Get(period => period.Meeting.Id == meeting.Id)
                .FirstOrDefault();

            // Fetch the change proposals associated to the meeting's movement record.
            var changeProposals = GetChangeProposals(meeting)
                .OrderBy(changeProposal => changeProposal.DocumentNumber);

            // For each change proposal...
            foreach (var changeProposal in changeProposals)
            {
                // Get the latest published change proposal revision for the meeting.
                var changeProposalRevision = changeProposal.GetLatestRevisionAvailableAtMeeting(meeting);

                // Calculate the section at the last meeting.
                var sectionAtLastMeeting = GetLastSectionMovementAtMeetingForChangeProposal(changeProposal, meeting.PreviousMeeting);

                // Calculate the last action date.
                var lastActionDate = LastActionDate(changeProposal, changeProposalRevision, meeting);

                // Calculate the online voting status.
                var onlineVotingStatus = GetVotingResultForVotingPeriod(changeProposalRevision, meetingVotingPeriod);

                // Calculate the section at this meeting.
                var lastMovementInMeeting = GetLastMovementDuringPhysicalMeeting(changeProposal, meeting);

                // Populate view model for document.
                var changeProposalViewModel = new MovementRecordChangeProposalModel
                {
                    ChangeProposal = changeProposal,
                    ChangeProposalRevision = changeProposalRevision,
                    LastActionDate = lastActionDate.ToString("dd-MMM-yyyy"),
                    SectionAtLastMeeting = sectionAtLastMeeting != null ? sectionAtLastMeeting.Section.Name : "-",
                    OnlineVotingStatus = onlineVotingStatus != null ? onlineVotingStatus.Name : "-",
                    LastMovementInMeeting = lastMovementInMeeting != null ? lastMovementInMeeting.Section.Name : "-"
                };

                // Is this a Multi Document document?
                if (changeProposal.IsMultiDocumentChangeProposal)
                {
                    // Do we have an existing Multi Document group to add this document to?
                    var existingMultiLinkCollection = model.MultiLinks.FirstOrDefault(
                        multilink => multilink.MultiDocumentGroup.Number == changeProposal.ChangeProposalGroup.Number);
                    if (existingMultiLinkCollection != null)
                    {
                        // Add to the Multi Document group.
                        existingMultiLinkCollection.ChangeProposals.Add(changeProposalViewModel);
                    }
                    else
                    {
                        // Create a new Multi Document group.
                        var newMultiLink = new MovementRecordMultiLinkModel()
                        {
                            MultiDocumentGroup = changeProposal.ChangeProposalGroup as MultiDocumentGroup,
                        };
                        newMultiLink.ChangeProposals.Add(changeProposalViewModel);

                        // Add to the Multi Document group.
                        model.MultiLinks.Add(newMultiLink);
                    }
                }
                else
                {
                    // Do we have an existing Single Document group to add this document to?
                    var existingSingleLinkCollection = model.SingleLinks.FirstOrDefault(
                        multilink => multilink.ConfigurationItem.Id == changeProposal.ConfigurationItem.Id);
                    if (existingSingleLinkCollection != null)
                    {
                        // Add to the Single Document group.
                        existingSingleLinkCollection.ChangeProposals.Add(changeProposalViewModel);
                    }
                    else
                    {
                        // Create a new Single Document group.
                        var newSingleLink = new MovementRecordSingleLinkModel()
                        {
                            ConfigurationItem = changeProposal.ConfigurationItem,
                        };
                        newSingleLink.ChangeProposals.Add(changeProposalViewModel);

                        // Add to the Single Document group.
                        model.SingleLinks.Add(newSingleLink);
                    }
                }
            }

            return model;
        }

        /// <summary>
        /// Gets the <see cref="ChangeProposal"/>s for the Movement Record.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> that Movement Record is for.</param>
        /// <returns>The <see cref="ChangeProposal"/>s for Movement Record.</returns>
        private IEnumerable<ChangeProposal> GetChangeProposals(Meeting meeting)
        {
            var previousMeeting = meeting.PreviousMeeting;

            // Fetch all change proposals for the meeting's group that were approved and given a votable movement before the end of the meeting.
            var changeProposalsOfInterest = _unitOfWork.GetRepository<ChangeProposal>()
                .Get(changeProposal =>
                    changeProposal.Group.Id == meeting.Group.Id &&
                    changeProposal.Revisions.Any(revision => revision.Status == RevisionStatus.Approved && revision.ApprovedDate <= meeting.End) &&
                    changeProposal.Movements
                        .Where(movement => movement.Meeting.End <= meeting.End)
                        .OrderByDescending(movement => movement.MovedTime)
                        .ThenByDescending(movement => movement.Section.MovementOrder)
                        .FirstOrDefault()
                        .Section.AllowVote);

            // Filter to only include change proposals that had no movement at the last meeting (ie: its new for this meeting)
            // or had a movement that at the last meeting can be voted on in this meeting.
            var changeProposalsForMovementRecord = changeProposalsOfInterest.Where(changeProposal =>
            {
                var previousMeetingMovement = GetLastSectionMovementAtMeetingForChangeProposal(changeProposal, meeting.PreviousMeeting);

                return previousMeetingMovement == null || previousMeetingMovement.Section.VoteFrom;
            });

            return changeProposalsForMovementRecord;
        }

        /// <summary>
        /// Determines the date of last action for the <see cref="ChangeProposal" />.
        /// </summary>
        /// <param name="changeProposal">The <see cref="ChangeProposal" /> to lookup.</param>
        /// <param name="changeProposalRevision">The latest published <see cref="ChangeProposal"/> <see cref="Revision"/> for the <see cref="Meeting"/>.</param>
        /// <param name="meeting">The <see cref="Meeting"/> the Movement Record is for.</param>
        /// <returns>The last action date.</returns>
        private DateTime LastActionDate(ChangeProposal changeProposal, Revision changeProposalRevision, Meeting meeting)
        {
            var actionDates = new List<DateTime>();

            // Add the last published date.
            actionDates.Add(changeProposalRevision.ApprovedDate.Value);

            // Add the last movement date.
            var lastMovementDate = GetLastSectionMovementAtMeetingForChangeProposal(changeProposal, meeting).MovedTime;
            actionDates.Add(lastMovementDate);

            // Add the last comment sheet published dates.
            var commentSheetPublishedDates = changeProposal.CommentSheets
                .Select(commentSheet => commentSheet.GetLatestRevisionAvailableAtMeeting(meeting))
                    .Where(revision => revision != null && revision.ApprovedDate.HasValue)
                    .Select(revision => revision.ApprovedDate.Value);
            actionDates.AddRange(commentSheetPublishedDates);

            // Is this a Multi Document change proposal?
            if (changeProposal.IsMultiDocumentChangeProposal)
            {
                // Add the last Multi Document comment sheet published dates.
                var multiLinkCommentSheetPublishedDates = changeProposal.ChangeProposalGroup.CommentSheets
                    .Select(commentSheet => commentSheet.GetLatestRevisionAvailableAtMeeting(meeting))
                        .Where(revision => revision != null && revision.ApprovedDate.HasValue)
                        .Select(revision => revision.ApprovedDate.Value);
                actionDates.AddRange(multiLinkCommentSheetPublishedDates);
            }

            // Return the latest date found.
            return actionDates.Max();
        }

        /// <summary>
        /// Determines the voting result of a <see cref="ChangeProposal" /> at a given <see cref="Meeting"/>.
        /// </summary>
        /// <param name="changeProposalRevision">The latest published <see cref="ChangeProposal"/> <see cref="Revision"/> for the <see cref="Meeting"/>.</param>
        /// <param name="votingPeriod">The <see cref="VotingPeriod"/> the Movement Record is for.</param>
        /// <returns>The voting result.</returns>
        private Section GetVotingResultForVotingPeriod(Revision changeProposalRevision, VotingPeriod votingPeriod)
        {
            var result = default(Section);

            // Check that the voting period is valid.
            if (votingPeriod != null)
            {
                // Fetch the votes for the change proposal revision.
                var votes = _unitOfWork.GetRepository<VotingHistory>()
                    .Get(history =>
                        history.RevisionVotingPeriodLink.Revision.Id == changeProposalRevision.Id &&
                        history.RevisionVotingPeriodLink.VotingPeriod.Id == votingPeriod.Id);

                // Has the document originator set the section to W?
                var sectionW = _unitOfWork.GetRepository<Section>().GetSection(SectionCode.W);
                if (votes.Any(vote => vote.VotingEntityId == changeProposalRevision.Document.Originator.Id && vote.SectionId == sectionW.Id))
                {
                    // Return Section W.
                    result = sectionW;
                }
                else
                {
                    // Return the lowest section voted for.
                    result = votes.Where(vote => vote.Section.MovementOrder == votes.Min(voteMin => voteMin.Section.MovementOrder))
                        .Select(vote => vote.Section)
                        .FirstOrDefault();
                }
            }

            return result;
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
                    .OrderByDescending(movement => movement.MovedTime)
                    .ThenByDescending(movement => movement.Section.MovementOrder)
                    .FirstOrDefault();
            }

            return lastMovement;
        }

        /// <summary>
        /// Gets the last movement made during the specified physical <see cref="Meeting"/>.
        /// </summary>
        /// <param name="changeProposal">The <see cref="ChangeProposal"/> to lookup.</param>
        /// <param name="meeting">The <see cref="Meeting"/> to lookup.</param>
        /// <returns>The last movement made during the specified physical <see cref="Meeting"/>.</returns>
        private Movement GetLastMovementDuringPhysicalMeeting(ChangeProposal changeProposal, Meeting meeting)
        {
            var lastMovementAtPhysicalMeeting = default(Movement);

            // Calculate the last movement for the specified meeting.
            var lastMovementAtMeeting = GetLastSectionMovementAtMeetingForChangeProposal(changeProposal, meeting);

            // Did the movement happen after the start of the meeting?
            if (lastMovementAtMeeting.MovedTime >= meeting.Start)
            {
                // Set this as the movement to be returned.
                lastMovementAtPhysicalMeeting = lastMovementAtMeeting;
            }

            return lastMovementAtPhysicalMeeting;
        }
    }
}
