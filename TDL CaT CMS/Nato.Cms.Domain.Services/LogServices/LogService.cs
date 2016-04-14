using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Configuration;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.Builders;
using Nato.Cms.Logging;

namespace Nato.Cms.Domain.Services.LogServices
{
    /// <summary>
    /// Service for working with <see cref="LogEntry"/> entities.
    /// </summary>
    public class LogService
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfwork;

        /// <summary>
        /// Log entry query builder for retrieving <see cref="LogEntry"/> entities based on a query.
        /// </summary>
        private readonly LogEntryQueryBuilder _logEntryQueryBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="LogService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work used for interaction with the database.</param>
        public LogService(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of work cannot be null.");
            }

            _unitOfwork = unitOfWork;
            _logEntryQueryBuilder = new LogEntryQueryBuilder(unitOfWork);
        }

        /// <summary>
        /// Retrieve the limit for the amount of logs that can be viewed at any one time.
        /// </summary>
        /// <returns>Limit for the amount of logs that can be viewed at any one time.</returns>
        public static int GetLogViewingLimit()
        {
            var limitValue = WebConfigurationManager.AppSettings["LogViewingLimit"];
            return Convert.ToInt32(limitValue);
        }

        /// <summary>
        /// Retrieve logs based on the provided filter.
        /// </summary>
        /// <param name="query">Query to filter the log entries by.</param>
        /// <returns>Logs that have been filtered via the query provided.</returns>
        public IEnumerable<ILogEntry> GetLogsByQuery(ILogEntryQuery query)
        {
            if (query == null)
            {
                throw new ArgumentNullException(nameof(query), "Query cannot be null.");
            }

            var logEntries = _logEntryQueryBuilder
                .WithFilter(query.ByFromDate)
                .WithFilter(query.ByToDate)
                .WithFilter(query.ByErrorType)
                .Build();

            var limitedEntries = logEntries
                .OrderByDescending(entry => entry.Time)
                .Take(GetLogViewingLimit());

            return limitedEntries;
        }

        /// <summary>
        /// Retrieve logs based on the <see cref="ILogEntry.ErrorReference"/>
        /// </summary>
        /// <param name="errorReference">Value to retrieve logs based on the <see cref="ILogEntry.ErrorReference"/></param>
        /// <returns>Logs that have been filtered via the error reference provided.</returns>
        public IEnumerable<ILogEntry> GetLogsByErrorReference(string errorReference)
        {
            IEnumerable<ILogEntry> logEntries = new List<LogEntry>();
            if (!string.IsNullOrWhiteSpace(errorReference))
            {
                logEntries = _logEntryQueryBuilder
                       .WithErrorReference(errorReference)
                       .Build();
            }

            return logEntries;
        }
    }
}
