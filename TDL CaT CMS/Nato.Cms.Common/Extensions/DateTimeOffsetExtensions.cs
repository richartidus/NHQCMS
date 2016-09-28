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
    }
}
