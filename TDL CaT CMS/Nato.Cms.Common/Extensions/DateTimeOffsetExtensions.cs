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
            // Remove any time element to the dates first.
            var returnDate = date.Date;

            // Set the time element to the end of the day.
            returnDate = returnDate.AddDays(1).AddSeconds(-1);

            // Return the modified date.
            return returnDate;
        }
    }
}
