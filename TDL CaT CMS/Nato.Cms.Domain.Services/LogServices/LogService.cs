using System;
using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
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
        }

        /// <summary>
        /// Retrieve logs based on the provided filter.
        /// </summary>
        /// <param name="query">Query to filter the log entries by.</param>
        /// <returns>Logs that have been filtered via the query provided.</returns>
        public IEnumerable<ILogEntry> GetLogs(ILogEntriesQuery query)
        {
            throw new NotImplementedException();
        }
    }
}
