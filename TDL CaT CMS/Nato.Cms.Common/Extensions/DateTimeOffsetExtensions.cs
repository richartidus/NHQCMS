using System;

namespace Nato.Cms.Common.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="DateTimeOffset"/>.
    /// </summary>
    public static class DateTimeOffsetExtensions
    {
        /// <summary>
        /// Sets date to the end of the day.
        /// </summary>
        /// <param name="date">The date to modify.</param>
        /// <returns>The modified date.</returns>
        public static DateTimeOffset ToEndOfDay(this DateTimeOffset date)
        {
            return date.Date.ToEndOfDay();
        }

        /// <summary>
        /// Round down the <see cref="DateTimeOffset.Minute"/> value to a certain point.
        /// </summary>
        /// <param name="dateTime">Date Time Offset instance to round.</param>
        /// <param name="minutesRound">The minutes value to round down to.</param>
        /// <returns>Date Time Offset, with <see cref="DateTimeOffset.Minute"/> value rounded down.</returns>
        public static DateTimeOffset RoundDownMinutes(this DateTimeOffset dateTime, uint minutesRound)
        {
            const uint maximumMinutes = 60;
            if (minutesRound >= maximumMinutes)
            {
                throw new ArgumentException($"Minutes round limit cannot exceed {maximumMinutes}.", nameof(minutesRound));
            }

            var minutesToRemove = (-dateTime.Minute % minutesRound);
            return dateTime.AddMinutes(minutesToRemove);
        }
    }
}
