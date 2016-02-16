using System;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Used to determine the following Meeting dates:
    ///     - End Association
    ///     - End Voting
    /// </summary>
    public class MeetingDatesHelper
    {
        /// <summary>
        /// The number of days to deduct from the Voting End date for the Voting Association.
        /// </summary>
        private const int VotingAssociationReduction = -14;

        /// <summary>
        /// The number of days to deduct from the Meeting start date for the End Voting period.
        /// </summary>
        private const int EndVotingReduction = -7;

        /// <summary>
        /// Results of the calculated Meeting Dates are stored here.
        /// </summary>
        private readonly MeetingDatesViewModel MeetingDates = new MeetingDatesViewModel();

        /// <summary>
        /// Local store of the meeting being set.
        /// </summary>
        private Meeting Meeting;

        /// <summary>
        /// Setting the meeting causes the Meeting Dates to be set.
        /// </summary>
        /// <param name="meeting">Meeting to set the dates for.</param>
        public void SetMeeting(Meeting meeting)
        {
            if (meeting != null)
            {
                Meeting = meeting;
                SetDates();
                SetMeetingDatesToEndOfDay();
            }
        }

        /// <summary>
        /// Logic for checking that a Meeting's Voting Association Date is less than the Voting End Date
        /// and that the Voting End Date is less than the Meeting Start Date.
        /// Ensures that any dates that come back from the view are set to the end of the day.
        /// </summary>
        /// <param name="model">Data from the users view.</param>
        /// <returns>True if the dates are acceptable.</returns>
        public bool Check(VotingPeriodViewModel model)
        {
            MeetingDates.EndAssociation = model.VotingAssociationEndDate;
            MeetingDates.EndVoting = model.EndDate;

            SetMeetingDatesToEndOfDay();

            model.EndDate = MeetingDates.EndVoting;
            model.VotingAssociationEndDate = MeetingDates.EndAssociation;

            return model.VotingAssociationEndDate < model.EndDate && model.EndDate < Meeting.Start;
        }

        /// <summary>
        /// Set the End Voting and End Association date based on the Meeting start date.
        /// </summary>
        private void SetDates()
        {
            MeetingDates.EndVoting = GetEndVoting();
            MeetingDates.EndAssociation = MeetingDates.EndVoting.AddDays(VotingAssociationReduction);
        }

        /// <summary>
        /// Gets the Voting end date for a given Meetings start date.
        /// </summary>
        /// <returns>First Friday which occurs more than 7 days before the meeting start date.</returns>
        private DateTime GetEndVoting()
        {
            var votingEndDate = Meeting.Start.AddDays(EndVotingReduction);
            var daysToAlterBy = ((int)DayOfWeek.Friday - (int)votingEndDate.DayOfWeek) % 7;
            if (daysToAlterBy >= 0)
            {
                daysToAlterBy = -7 - (daysToAlterBy * -1);
            }

            return votingEndDate.AddDays(daysToAlterBy);
        }

        /// <summary>
        /// Sets the Voting End date and Voting Association date to the end of the day set.
        /// </summary>
        private void SetMeetingDatesToEndOfDay()
        {
            // Remove any time element to the dates first.
            MeetingDates.EndVoting = MeetingDates.EndVoting.Date;
            MeetingDates.EndAssociation = MeetingDates.EndAssociation.Date;

            // Set the time element to the end of the day.
            MeetingDates.EndVoting = MeetingDates.EndVoting.AddDays(1).AddSeconds(-1);
            MeetingDates.EndAssociation = MeetingDates.EndAssociation.AddDays(1).AddSeconds(-1);
        }

        /// <summary>
        /// Returns the <see cref="MeetingDatesViewModel"/> including the calculated dates
        /// for both the End Voting and Voting Association.
        /// </summary>
        /// <returns>Model containing both End Voting and Voting Association dates.</returns>
        public MeetingDatesViewModel GetDates()
        {
            return MeetingDates;
        }
    }
}
