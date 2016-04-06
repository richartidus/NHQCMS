using Nato.Cms.Logging;

namespace Nato.Cms.Domain.Services.LogServices
{
    /// <summary>
    /// Represents a query object for retrieving log entries.
    /// </summary>
    public interface ILogEntriesQuery
    {
        /// <summary>
        /// Provide a boolean value as to whether an entry
        /// should be contained within the returned filtered objects via a date value.
        /// </summary>
        /// <param name="entry">Log Entry to determine filter compliance for.</param>
        /// <returns>Boolean value as to whether an entry should be contained within the returned
        /// filtered objects.</returns>
        bool ByDate(ILogEntry entry);

        /// <summary>
        /// Provide a boolean value as to whether an entry
        /// should be contained within the returned filtered objects via a starting time value.
        /// </summary>
        /// <param name="entry">Log Entry to determine filter compliance for.</param>
        /// <returns>Boolean value as to whether an entry should be contained within the returned
        /// filtered objects.</returns>
        bool ByFromTime(ILogEntry entry);

        /// <summary>
        /// Provide a boolean value as to whether an entry
        /// should be contained within the returned filtered objects via an ending time value.
        /// </summary>
        /// <param name="entry">Log Entry to determine filter compliance for.</param>
        /// <returns>Boolean value as to whether an entry should be contained within the returned
        /// filtered objects.</returns>
        bool ByToTime(ILogEntry entry);

        /// <summary>
        /// Provide a boolean value as to whether an entry
        /// should be contained within the returned filtered objects via an error type value.
        /// </summary>
        /// <param name="entry">Log Entry to determine filter compliance for.</param>
        /// <returns>Boolean value as to whether an entry should be contained within the returned
        /// filtered objects.</returns>
        bool ByErrorType(ILogEntry entry);

        /// <summary>
        /// Provide a boolean value as to whether an entry
        /// should be contained within the returned filtered objects via an error reference value
        /// </summary>
        /// <param name="entry">Log Entry to determine filter compliance for.</param>
        /// <returns>Boolean value as to whether an entry should be contained within the returned
        /// filtered objects.</returns>
        bool ByErrorReference(ILogEntry entry);
    }
}
