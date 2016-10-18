using System;
using System.Globalization;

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

        /// <summary>
        /// Generates a formatted date range.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>The formatted date range.</returns>
        public static string FormattedDateRange(DateTime startDate, DateTime endDate)
        {
            var returnFormatted = default(string);

            if (startDate.Month == endDate.Month)
            {
                returnFormatted = string.Format(
                    "{0:D2} to {1:D2} {2} {3}",
                    startDate.Day,
                    endDate.Day,
                    CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(startDate.Month),
                    startDate.Year);
            }
            else
            {
                returnFormatted = string.Format(
                    "{0:D2} {1} to {2:D2} {3} {4}",
                    startDate.Day,
                    CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(startDate.Month),
                    endDate.Day,
                    CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(endDate.Month),
                    startDate.Year);
            }

            return returnFormatted;
        }
    }
}
