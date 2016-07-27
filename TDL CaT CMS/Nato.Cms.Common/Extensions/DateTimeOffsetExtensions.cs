using System;

namespace Nato.Cms.Common.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="DateTimeOffset"/>.
    /// </summary>
    public static class DateTimeOffsetExtensions
    {
        /// <summary>
        /// Gets the last second of the date in a <see cref="DateTimeOffset"/>.
        /// </summary>
        /// <param name="dateTimeOffset">Date / time to get the end of day from.</param>
        /// <returns>End of the day for the passed date / time.</returns>
        /// <remarks>
        /// Calculates the end of the day by taking the <see cref="DateTimeOffset.Date"/> component of the object,
        /// adding a day to it, and then subtracting 1 second to get the last moment of the day.
        /// </remarks>
        public static DateTimeOffset GetUtcEndOfDay(this DateTimeOffset dateTimeOffset)
        {
            return dateTimeOffset.UtcDateTime.Date.AddDays(1).AddSeconds(-1);
        }
    }
}
