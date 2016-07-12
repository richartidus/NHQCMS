using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Interfaces;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.Exceptions;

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
        private readonly MeetingDatesViewModel _meetingDates = new MeetingDatesViewModel();

        /// <summary>
        /// Local store of the meeting being set.
        /// </summary>
        private Meeting _meeting;

        /// <summary>
        /// Setting the meeting causes the Meeting Dates to be set.
        /// </summary>
        /// <param name="meeting">Meeting to set the dates for.</param>
        public void SetMeeting(Meeting meeting)
        {
            if (meeting != null)
            {
                _meeting = meeting;
                SetDates();
                SetMeetingDatesToEndOfDay();
            }
        }

        /// <summary>
        /// Returns the <see cref="MeetingDatesViewModel"/> including the calculated dates
        /// for both the End Voting and Voting Association.
        /// </summary>
        /// <returns>Model containing both End Voting and Voting Association dates.</returns>
        public MeetingDatesViewModel GetDates()
        {
            return _meetingDates;
        }

        /// <summary>
        /// Logic for checking that a Meeting's Voting Association Date is less than the Voting End Date
        /// and that the Voting End Date is less than the Meeting Start Date.
        /// Ensures that any dates that come back from the view are set to the end of the day.
        /// </summary>
        /// <param name="model">Data from the users view.</param>
        /// <exception cref="ModelInvalidException">Thrown if the model is invalid.</exception>
        public void Check(INewMeetingDateViewModel model)
        {
            _meetingDates.EndAssociation = model.VotingAssociationEndDate;
            _meetingDates.EndVoting = model.VotingPeriodEndDate;

            SetMeetingDatesToEndOfDay();

            model.VotingPeriodEndDate = _meetingDates.EndVoting;
            model.VotingAssociationEndDate = _meetingDates.EndAssociation;

            CheckDates(model);
        }

        /// <summary>
        /// Check model for errors. Adds errors to the model and throws <see cref="ModelInvalidException"/> if errors exist.
        /// </summary>
        /// <param name="model">Model to validate.</param>
        /// <exception cref="ModelInvalidException">Thrown if the model is invalid.</exception>
        private void CheckDates(INewMeetingDateViewModel model)
        {
            var modelErrors = new Dictionary<string, string>();

            if (model.VotingAssociationEndDate <= model.VotingPeriodStartDate)
            {
                modelErrors.Add(nameof(model.VotingAssociationEndDate), "Voting Association End Date must be after the Voting Period Start Date.");
            }

            if (model.VotingAssociationEndDate >= model.VotingPeriodEndDate)
            {
                modelErrors.Add(nameof(model.VotingAssociationEndDate), "Voting Association End Date must be before the Voting Period End Date.");
            }

            if (model.VotingPeriodEndDate <= model.VotingPeriodStartDate)
            {
                modelErrors.Add(nameof(model.VotingPeriodEndDate), "Voting Period End Date must be after the Voting Period Start Date.");
            }

            if (model.VotingPeriodEndDate >= _meeting.End)
            {
                modelErrors.Add(nameof(model.VotingPeriodEndDate), $"Voting Period End Date must be before the Meeting End Date ({_meeting.End.ToShortDateString()}).");
            }

            if (modelErrors.Any())
            {
                throw new ModelInvalidException(modelErrors);
            }
        }

        /// <summary>
        /// Set the End Voting and End Association date based on the Meeting start date.
        /// </summary>
        private void SetDates()
        {
            _meetingDates.EndVoting = GetEndVoting();
            _meetingDates.EndAssociation = _meetingDates.EndVoting.AddDays(VotingAssociationReduction);
        }

        /// <summary>
        /// Gets the Voting end date for a given Meetings start date.
        /// </summary>
        /// <returns>First Friday which occurs more than 7 days before the meeting start date.</returns>
        private DateTime GetEndVoting()
        {
            var votingEndDate = _meeting.Start.AddDays(EndVotingReduction);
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
            _meetingDates.EndVoting = _meetingDates.EndVoting.Date;
            _meetingDates.EndAssociation = _meetingDates.EndAssociation.Date;

            // Set the time element to the end of the day.
            _meetingDates.EndVoting = _meetingDates.EndVoting.AddDays(1).AddSeconds(-1);
            _meetingDates.EndAssociation = _meetingDates.EndAssociation.AddDays(1).AddSeconds(-1);
        }
    }
}
