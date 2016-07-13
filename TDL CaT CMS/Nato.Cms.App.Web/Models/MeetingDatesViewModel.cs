using System;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Model containing the End Association and End Voting end dates for a given Meeting.
    /// </summary>
    public class MeetingDatesViewModel
    {
        /// <summary>
        /// The End Association for the Meeting (default two weeks before the Voting End).
        /// </summary>
        public DateTime VotingAssociationEndDate { get; internal set; }

        /// <summary>
        /// The End Voting for the Meeting (default one week before the Meeting Start).
        /// </summary>
        public DateTime VotingPeriodEndDate { get; internal set; }
    }
}
