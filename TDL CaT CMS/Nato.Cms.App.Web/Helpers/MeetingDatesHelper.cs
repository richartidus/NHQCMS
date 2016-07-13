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
    ///     - Document Voting Association End
    ///     - Voting Period End
    /// </summary>
    public class MeetingDatesHelper
    {
        /// <summary>
        /// The number of days to deduct from the Voting End date for the Voting Association.
        /// </summary>
        private const int DocumentVotingAssociationEndReduction = -14;

        /// <summary>
        /// The number of days to deduct from the Meeting start date for the End Voting period.
        /// </summary>
        private const int VotingPeriodEndReduction = -7;

        /// <summary>
        /// Local store of the meeting being set.
        /// </summary>
        private readonly Meeting _meeting;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingDatesHelper"/> class.
        /// </summary>
        /// <param name="meeting">Meeting to set the dates for.</param>
        public MeetingDatesHelper(Meeting meeting)
        {
            if (meeting == null)
            {
                throw new ArgumentNullException(nameof(meeting));
            }

            _meeting = meeting;
        }

        /// <summary>
        /// Returns the <see cref="MeetingDatesViewModel"/> including the calculated default dates
        /// for both the voting period end and voting association end.
        /// </summary>
        /// <returns>Model containing both End Voting and Voting Association dates.</returns>
        public MeetingDatesViewModel GetDefaultDates()
        {
            var votingPeriodEnd = DateToEndOfDay(CalculateDefaultVotingPeriodEnd());

            return new MeetingDatesViewModel
            {
                VotingAssociationEndDate = votingPeriodEnd.AddDays(DocumentVotingAssociationEndReduction),
                VotingPeriodEndDate = votingPeriodEnd
            };
        }

        /// <summary>
        /// Ensures that any dates that come back from the view are set to the end of the day and that they are valid values.
        /// </summary>
        /// <param name="model">Data from the users view.</param>
        /// <exception cref="ModelInvalidException">Thrown if the model is invalid.</exception>
        public void Check(INewMeetingDateViewModel model)
        {
            // Ensure dates provided are set to the end of day.
            model.VotingPeriodEndDate = DateToEndOfDay(model.VotingPeriodEndDate);
            model.VotingAssociationEndDate = DateToEndOfDay(model.VotingAssociationEndDate);

            // Check for errors.
            var modelErrors = new Dictionary<string, string>();

            // Ensure the voting association end date is after the voting period start date.
            if (model.VotingAssociationEndDate <= model.VotingPeriodStartDate)
            {
                modelErrors.Add(nameof(model.VotingAssociationEndDate), "Voting Association End Date must be after the Voting Period Start Date.");
            }

            // Ensure the voting association end date is before the voting period end date.
            if (model.VotingAssociationEndDate >= model.VotingPeriodEndDate)
            {
                modelErrors.Add(nameof(model.VotingAssociationEndDate), "Voting Association End Date must be before the Voting Period End Date.");
            }

            // Ensure the voting period end date is after the voting period start date.
            if (model.VotingPeriodEndDate <= model.VotingPeriodStartDate)
            {
                modelErrors.Add(nameof(model.VotingPeriodEndDate), "Voting Period End Date must be after the Voting Period Start Date.");
            }

            // Ensure the voting period end date is before the meeting start date.
            if (model.VotingPeriodEndDate >= _meeting.End)
            {
                modelErrors.Add(nameof(model.VotingPeriodEndDate), $"Voting Period End Date must be before the Meeting End Date ({_meeting.End.ToShortDateString()}).");
            }

            // If there are any errors then throw.
            if (modelErrors.Any())
            {
                throw new ModelInvalidException(modelErrors);
            }
        }

        /// <summary>
        /// Calculates the default voting period end date for a given meetings start date.
        /// </summary>
        /// <returns>The first Friday which occurs more than 7 days before the meeting start date.</returns>
        private DateTime CalculateDefaultVotingPeriodEnd()
        {
            // Remove the default number of days.
            var returnDate = _meeting.Start.AddDays(VotingPeriodEndReduction);

            // Calculate number of days to adjust by so that the end date is on a Friday.
            var daysToAlterBy = ((int)DayOfWeek.Friday - (int)returnDate.DayOfWeek) % 7;
            if (daysToAlterBy >= 0)
            {
                daysToAlterBy = -7 - (daysToAlterBy * -1);
            }

            // Return the adjusted date.
            return returnDate.AddDays(daysToAlterBy);
        }

        /// <summary>
        /// Sets date to the end of the day.
        /// </summary>
        /// <param name="date">The date to modify.</param>
        /// <returns>The modified date.</returns>
        private DateTime DateToEndOfDay(DateTime date)
        {
            // Remove any time element to the dates first.
            var returnDate = date.Date;

            // Set the time element to the end of the day.
            returnDate = returnDate.AddDays(1).AddSeconds(-1);

            // Return the modified date.
            return returnDate;
        }
    }
}
