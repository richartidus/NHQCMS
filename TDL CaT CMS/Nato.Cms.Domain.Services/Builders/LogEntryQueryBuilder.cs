using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Logging;

namespace Nato.Cms.Domain.Services.Builders
{
    /// <summary>
    /// Builder for a <see cref="ILogEntryQuery"/> result set.
    /// </summary>
    public class LogEntryQueryBuilder
    {
        /// <summary>
        /// List of filters to be run against the returned data set from the database.
        /// </summary>
        private IList<Func<LogEntry, bool>> _filters = new List<Func<LogEntry, bool>>();

        /// <summary>
        /// Unit of work for database interactions.
        /// </summary>
        private UnitOfWork _unitOfwork;

        /// <summary>
        /// Initializes a new instance of the <see cref="LogEntryQueryBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for database interactions.</param>
        public LogEntryQueryBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of work cannot be null.");
            }

            _unitOfwork = unitOfWork;
        }

        /// <summary>
        /// Create a new query for the builder to run.
        /// </summary>
        /// <returns>Query builder with filters removed.</returns>
        public LogEntryQueryBuilder NewQuery()
        {
            _filters = new List<Func<LogEntry, bool>>();

            return this;
        }

        /// <summary>
        /// Add a filter to the dataset which will be applied against the returned dataset
        /// via a <see cref="LogEntry.ErrorReference"/>.
        /// </summary>
        /// <param name="errorReference">Error reference to filter items down with.</param>
        /// <returns>Builder with the error reference filter applied.</returns>
        public LogEntryQueryBuilder WithErrorReference(string errorReference)
        {
            _filters.Add((entry) =>
            {
                return entry.ErrorReference != null
                ? entry.ErrorReference.Contains(errorReference)
                : false;
            });

            return this;
        }

        /// <summary>
        /// Add a filter that will be applied against the returned dataset.
        /// </summary>
        /// <param name="filter">Filter to apply to the returned dataset.</param>
        /// <returns>Builder with the filter applied to the returned dataset.</returns>
        /// <remarks>Multiple filters can be applied.</remarks>
        public LogEntryQueryBuilder WithFilter(Func<ILogEntry, bool> filter)
        {
            _filters.Add(filter);

            return this;
        }

        /// <summary>
        /// Run the query, and return the data set.
        /// </summary>
        /// <returns>Set of log entries.</returns>
        public IEnumerable<ILogEntry> Build()
        {
            var logEntries = _unitOfwork.GetRepository<LogEntry>().Get();
            foreach (var filter in _filters)
            {
                logEntries = logEntries.Where(filter);
            }

            return logEntries.ToList();
        }
    }
}
