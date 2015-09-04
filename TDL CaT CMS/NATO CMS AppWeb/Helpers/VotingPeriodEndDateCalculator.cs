using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Helpers
{
    public class VotingPeriodEndDateCalculator
    {
        /// <summary>
        /// Gets the suggested closing date for the voting period two weeks in the future on a Friday.
        /// The suggested date will always be the closest Friday.
        /// </summary>
        /// <param name="end">Start date of the voting period.</param>
        /// <returns>Date two weeks from the <see cref="start"/>, to the closest Friday.</returns>
        public DateTime GetVotingPeriodEndDate(DateTime end)
        {
            var dateTwoWeeksFromNow = end.AddDays(-14);
            var daysToAlterBy = ((int)DayOfWeek.Friday - (int)end.DayOfWeek) % 7;
            if (daysToAlterBy > 3)
                daysToAlterBy = 7 - daysToAlterBy * -1;

            return dateTwoWeeksFromNow.AddDays(daysToAlterBy);
        }
    }
}