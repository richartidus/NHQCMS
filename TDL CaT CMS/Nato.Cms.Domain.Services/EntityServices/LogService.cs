using System;
using System.Collections.Generic;
using System.Reflection;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.Builders;
using Nato.Cms.Logging;
using Nato.Cms.Logging.Attributes;

namespace Nato.Cms.Domain.Services.EntityServices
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
        /// Gets a list of filterable log types.
        /// </summary>
        /// <returns>Logs types that can be filtered by.</returns>
        public static IEnumerable<LogType> GetFilterableLogTypes()
        {
            var filterableLogTypes = new List<LogType>();

            var enumType = typeof(LogType);
            var fieldInfos = enumType.GetFields(BindingFlags.Public | BindingFlags.Static);

            foreach (var fieldInfo in fieldInfos)
            {
                if (!EnumHelper.CheckIfAttributeExistsOnField(fieldInfo, typeof(ExcludeLogAttribute)))
                {
                    var constantValue = EnumHelper.GetFieldConstantValue(fieldInfo);
                    filterableLogTypes.Add((LogType)constantValue);
                }
            }

            return filterableLogTypes;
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

            return logEntries;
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
