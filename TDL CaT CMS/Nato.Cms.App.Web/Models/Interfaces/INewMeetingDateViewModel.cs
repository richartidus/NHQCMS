using System;

namespace Nato.Cms.App.Web.Models.Interfaces
{
    /// <summary>
    /// Represents the new dates for voting and document association periods within a new meeting.
    /// </summary>
    public interface INewMeetingDateViewModel
    {
        /// <summary>
        /// Gets or sets the Voting Period Start Date for the meeting.
        /// </summary>
        DateTimeOffset VotingPeriodStartDate { get; set; }

        /// <summary>
        /// Gets or sets the Voting Period End Date for the meeting.
        /// </summary>
        DateTimeOffset VotingPeriodEndDate { get; set; }

        /// <summary>
        /// Gets or sets the Document Voting Association End Date for the meeting.
        /// </summary>
        DateTimeOffset VotingAssociationEndDate { get; set; }
    }
}