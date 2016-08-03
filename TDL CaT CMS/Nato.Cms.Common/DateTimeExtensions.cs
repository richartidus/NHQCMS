using System;

namespace Nato.Cms.Common
{
    /// <summary>
    /// Extension methods for DateTime type
    /// </summary>
    public static class DateTimeExtensions
    {
        /// <summary>
        /// Changes the kind to UTC
        /// </summary>
        /// <param name="dateTime">Date time to change kind of</param>
        /// <returns>Modifed date time</returns>
        public static DateTime ChangeKindToUTC(this DateTime dateTime)
        {
            return DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
        }

        /// <summary>
        /// Sets date to the end of the day.
        /// </summary>
        /// <param name="date">The date to modify.</param>
        /// <returns>The modified date.</returns>
        public static DateTime ToEndOfDay(this DateTime date)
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
