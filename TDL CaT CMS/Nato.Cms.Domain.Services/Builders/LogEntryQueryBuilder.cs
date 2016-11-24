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
        /// Unit of work for database interactions.
        /// </summary>
        private UnitOfWork _unitOfwork;

        /// <summary>
        /// Error reference filter.
        /// </summary>
        private string _errorReference;

        /// <summary>
        /// Log entry query filter.
        /// </summary>
        private ILogEntryQuery _logEntryQuery;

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
            _errorReference = null;
            _logEntryQuery = null;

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
            _errorReference = errorReference;

            return this;
        }

        /// <summary>
        /// Add a filter that will be applied against the returned dataset.
        /// </summary>
        /// <param name="logEntryQuery">Filters to apply to the returned dataset.</param>
        /// <returns>Builder with the filter applied to the returned dataset.</returns>
        public LogEntryQueryBuilder WithQuery(ILogEntryQuery logEntryQuery)
        {
            logEntryQuery.Validate();
            _logEntryQuery = logEntryQuery;

            return this;
        }

        /// <summary>
        /// Run the query, and return the data set.
        /// </summary>
        /// <returns>Set of log entries.</returns>
        public IEnumerable<ILogEntry> Build()
        {
            IEnumerable<ILogEntry> logs = new List<ILogEntry>();

            if (string.IsNullOrWhiteSpace(_errorReference) == false)
            {
                logs = _unitOfwork.GetRepository<LogEntry>().UnderlyingDbSet()
                    .Where(entry => entry.ErrorReference != null && entry.ErrorReference.Contains(_errorReference));
            }
            else if (_logEntryQuery != null)
            {
                var levelTypes = _logEntryQuery.LogTypes.Select(logType => logType.ToLevel());

                logs = _unitOfwork.GetRepository<LogEntry>().UnderlyingDbSet()
                    .Where(entry => entry.Time <= _logEntryQuery.ToDate)
                    .Where(entry => entry.Time >= _logEntryQuery.FromDate)
                    .Where(entry => levelTypes.Contains(entry.Level));
            }

            var results = logs.ToList();
            return results;
        }
    }
}
