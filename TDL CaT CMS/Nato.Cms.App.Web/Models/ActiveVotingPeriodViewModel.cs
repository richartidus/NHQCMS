using System;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models
{
    public class ActiveVotingPeriodViewModel
    {
        public Dictionary<int, VotingDocumentData> Documents { get; set; }

        public List<MovementData> Movements { get; set; }

        public string GroupName { get; set; }

        public int GroupId { get; set; }

        public string ParticipatingEntityName { get; set; }

        public Dictionary<int, int> VotedMovementIds { get; set; }

        public Dictionary<int, bool> ConfirmedVotes { get; set; }
    }

    public class VotingDocumentData
    {
        public int RevisionId { get; set; }

        public int ChangeProposalId { get; set; }

        public string Title { get; set; }

        public string Section { get; set; }

        public int SectionId { get; set; }

        public string Name { get; set; }

        public int MoveOrder { get; set; }

        public string DocumentTitle { get; set; }

        public TimeSpan TimeRemaining { get; set; }

        public string SectionVotedTo { get; internal set; }

        public bool HasVotedOnBefore { get; internal set; }
    }

    public class MovementData
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public bool AllowVote { get; set; }

        public int MoveOrder { get; set; }
    }
}
