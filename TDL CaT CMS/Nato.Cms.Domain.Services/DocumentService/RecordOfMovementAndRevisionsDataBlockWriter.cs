using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Responsible for taking a Change Proposal and returning a list of strings that represent the a line in the 
    /// Record Of Movements and Revisions block that appears in word
    /// </summary>
    public class RecordOfMovementAndRevisionsDataBlockWriter
    {
        /// <summary>
        /// Change proposal being processed
        /// </summary>
        private ChangeProposal m_changeProposal { get; set; }

        /// <summary>
        /// Record of movements and revisions data block lines that have been generated
        /// </summary>
        private List<string> m_dataBlock { get; set; }

        /// <summary>
        /// Determines the contents that should appear in the Record of Movements and Revisions block and returns it as an enumerable of strings
        /// Each entry represents a new line in the block
        /// </summary>
        /// <param name="changeProposal">Change proposal to write block for</param>
        /// <returns>List of string representing each line</returns>
        public IEnumerable<string> WriteDataBlock(ChangeProposal changeProposal)
        {
            m_dataBlock = new List<string>();

            m_changeProposal = changeProposal;

            if (m_changeProposal.OnlyContainsDrafts)
            {
                WriteDataBlockForDraftRevisionZeroChangeProposal();
            }
            else
            {
                var meetings = GetMeetingsWithActivity();

                foreach (var meeting in meetings)
                {
                    var revisionsSubmittedAtMeeting = m_changeProposal.Revisions.Where(r => r.Meeting.Equals(meeting));

                    if (revisionsSubmittedAtMeeting.Any())
                    {
                        ProcessMeetingWithNewRevisionSubmissions(revisionsSubmittedAtMeeting, meeting);
                    }
                    else if (GetFinalMovementAtMeeting(meeting) != null)
                    {
                        ProcessMeetingWithNoNewSubmissions(meeting);
                    }
                }
            }

            return m_dataBlock;
        }

        /// <summary>
        /// Processes a meeting where no new revisions were raised
        /// </summary>
        /// <param name="meeting">Meeting to process</param>
        private void ProcessMeetingWithNoNewSubmissions(Meeting meeting)
        {
            var movementForProposalAtMeeting = GetFinalMovementAtMeeting(meeting);
            var section = movementForProposalAtMeeting.Section;
            var revision = GetLatestRevisionAtMeeting(meeting);

            var sectionText = section != null ? section.Name.PadLeft(2, ' ') : string.Empty;
            m_dataBlock.Add(string.Format("M{0} R{1},{2}", meeting.Number, revision.RevisionNumber, sectionText));
        }

        /// <summary>
        /// Process revisions that were submitted at the meeting being processed
        /// </summary>
        /// <param name="revisionsSubmittedAtMeeting"></param>
        /// <param name="meeting"></param>
        private void ProcessMeetingWithNewRevisionSubmissions(
            IEnumerable<Revision> revisionsSubmittedAtMeeting, 
            Meeting meeting)
        {
            foreach (var revision in revisionsSubmittedAtMeeting)
            {
                if (IsLastRevisisionSubmittedAtMeetingOfSubmission(revision) &&
                    GetFinalMovementForProposalAtMeeting(revision.Meeting) != null)
                {
                    var finalMovement = GetFinalMovementForProposalAtMeeting(revision.Meeting);
                    var sectionForRevision = finalMovement.Section;
                    var sectionText = sectionForRevision != null
                        ? sectionForRevision.Name.PadLeft(2, ' ')
                        : string.Empty;
                    m_dataBlock.Add(
                        string.Format("M{0} R{1},{2}", meeting.Number, revision.RevisionNumber, sectionText));
                }
                else
                {
                    m_dataBlock.Add(string.Format("M{0} R{1},", meeting.Number, revision.RevisionNumber));
                }
            }
        }

        /// <summary>
        /// Returns the latest revision available at time of the meeting
        /// </summary>
        /// <returns></returns>
        private Revision GetLatestRevisionAtMeeting(Meeting meeting)
        {
            var latestRevisionAtMeeting =
                m_changeProposal.Revisions.Where(revision => revision.Meeting.End <= meeting.End)
                    .OrderByDescending(revision => revision.RevisionNumber)
                    .FirstOrDefault();

            return latestRevisionAtMeeting;
        }

        /// <summary>
        /// Gets the final movement at the meeting
        /// </summary>
        /// <param name="meeting"></param>
        /// <returns></returns>
        private Movement GetFinalMovementAtMeeting(Meeting meeting)
        {
            return
                m_changeProposal.Movements.FirstOrDefault(
                    movement => movement.Meeting.Equals(meeting) && IsFinalMovementForProposalAtMeeting(movement));
        }

        /// <summary>
        /// Returns a list of meetings that this change proposal had activity
        /// </summary>
        /// <returns></returns>
        private IEnumerable<Meeting> GetMeetingsWithActivity()
        {
            var meetingsWithActivity = new List<Meeting>();

            meetingsWithActivity.AddRange(GetMeetingsWhereRevisionsWereSubmitted());
            meetingsWithActivity.AddRange(GetMeetingsWhereMovementsWereAgreed());

            return meetingsWithActivity.Distinct().OrderBy(m => m.Number);
        }

        /// <summary>
        /// Meetings where a revision/s was submitted
        /// </summary>
        /// <returns></returns>
        private IEnumerable<Meeting> GetMeetingsWhereRevisionsWereSubmitted()
        {
            var meetings = m_changeProposal.Revisions.Select(revision => revision.Meeting)
                .Distinct();

            return meetings;
        }

        /// <summary>
        /// Returns a list of meetings where a movement was agreed during the physical meeting
        /// </summary>
        /// <returns></returns>
        private IEnumerable<Meeting> GetMeetingsWhereMovementsWereAgreed()
        {
            var meetings = m_changeProposal.Movements.Where(IsFinalMovementForProposalAtMeeting)
                .Select(movement => movement.Meeting)
                .Distinct();

            return meetings;
        }

        /// <summary>
        /// Determines the final section movement of the proposal at the specified meeting
        /// </summary>
        /// <param name="meeting"></param>
        /// <returns></returns>
        private bool IsFinalMovementForProposalAtMeeting(Movement movement)
        {
            var finalMovementAtMeeting =
                m_changeProposal.Movements.Where(
                    m => m.Meeting.Equals(movement.Meeting) && m.MovedTime >= movement.Meeting.Start)
                    .OrderByDescending(m => m.Section.MovementOrder)
                    .ThenByDescending(m => m.MovedTime)
                    .FirstOrDefault();

            return movement.Equals(finalMovementAtMeeting);
        }

        /// <summary>
        /// Writes the data block for a change proposal that is at revision 0 and hasn't been published yet
        /// </summary>
        /// <param name="changeProposal"></param>
        /// <param name="dataBlock"></param>
        private void WriteDataBlockForDraftRevisionZeroChangeProposal()
        {
            var revision = m_changeProposal.GetUnpublishedRevision();
            m_dataBlock.Add(string.Format("M{0} R{1},", revision.Meeting.Number, revision.RevisionNumber));
        }

        /// <summary>
        /// Determines the final section movement of the proposal at the specified meeting
        /// </summary>
        /// <param name="meeting"></param>
        /// <returns></returns>
        private Movement GetFinalMovementForProposalAtMeeting(Meeting meeting)
        {
            var movement =
                m_changeProposal.Movements.Where(m => m.Meeting.Equals(meeting) && m.MovedTime >= meeting.Start)
                    .OrderByDescending(m => m.Section.MovementOrder)
                    .ThenByDescending(m => m.MovedTime)
                    .FirstOrDefault();

            return movement;
        }

        /// <summary>
        /// Revision was the last revision of proposal to be submitted at meeting
        /// </summary>
        /// <param name="revision"></param>
        /// <param name="meeting"></param>
        /// <returns></returns>
        private bool IsLastRevisisionSubmittedAtMeetingOfSubmission(Revision revision)
        {
            var revisionsSubmittedAtMeeting = m_changeProposal.Revisions.Where(r => r.Meeting.Equals(revision.Meeting))
                .OrderByDescending(r => r.RevisionNumber)
                .FirstOrDefault();

            return revision.Equals(revisionsSubmittedAtMeeting);
        }
    }
}
