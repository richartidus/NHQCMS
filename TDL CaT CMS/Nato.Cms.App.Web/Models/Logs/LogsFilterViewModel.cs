using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Configuration;
using Nato.Cms.App.Web.Builders.BuilderQueries;
using Nato.Cms.Domain.Services.LogServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Models.Logs
{
    /// <summary>
    /// View model used to represent the filters provided for retrieving Log entities.
    /// </summary>
    public class LogsFilterViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LogsFilterViewModel"/> class.
        /// </summary>
        /// <param name="query">Query to construct the view model from.</param>
        /// <param name="logViewingLimit">Viewing limit for logs.</param>
        public LogsFilterViewModel(LogEntryQuery query, int logViewingLimit)
        {
            TimeFrom = query.FromDate;
            TimeTo = query.ToDate;
            LogTypes = GetLogTypes(query.LogTypes);
            LogViewingLimit = logViewingLimit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LogsFilterViewModel"/> class.
        /// </summary>
        /// <remarks>Empty constructor required by MVC binding.</remarks>
        public LogsFilterViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the starting time and date that the log entities should be equal to or later.
        /// </summary>
        [Required]
        public DateTime TimeFrom { get; set; }

        /// <summary>
        /// Gets or sets the ending time and date that the log entities should be equal to or earlier.
        /// </summary>
        [Required]
        public DateTime TimeTo { get; set; }

        /// <summary>
        /// Gets or sets the available types of logs that the log entities can be filtered by. Also stores
        /// the default selection values.
        /// </summary>
        public Dictionary<LogType, bool> LogTypes { get; set; }

        /// <summary>
        /// Gets or sets the log types that have been selected for filtering the entities.
        /// </summary>
        [Required]
        public IEnumerable<LogType> SelectedLogTypes { get; set; }

        /// <summary>
        /// Gets the limit of the amount of logs that can be viewed at any one time.
        /// </summary>
        public int LogViewingLimit { get; private set; }

        /// <summary>
        /// Convert the view model into a query object.
        /// </summary>
        /// <returns>Query object, constructed from the view model.</returns>
        public ILogEntryQuery ToQuery()
        {
            var query = new LogEntryQuery()
            {
                FromDate = TimeFrom,
                ToDate = TimeTo,
                LogTypes = SelectedLogTypes
            };

            return query;
        }

        /// <summary>
        /// Create a new <see cref="Dictionary{TKey, TValue}"/> containing all of the values
        /// within the <see cref="LogType"/> enum, and a boolean value indicating whether the
        /// value has been selected.
        /// </summary>
        /// <param name="logTypes">Log types that have been selected.</param>
        /// <returns>
        /// New <see cref="Dictionary{TKey, TValue}"/>, indicating which values
        /// have been selected.
        /// </returns>
        private Dictionary<LogType, bool> GetLogTypes(IEnumerable<LogType> logTypes)
        {
            var enumValues = Enum.GetValues(typeof(LogType)).Cast<LogType>();
            var dictionary = new Dictionary<LogType, bool>();
            foreach (var enumValue in enumValues)
            {
                var isSelected = logTypes.Contains(enumValue);
                dictionary.Add(enumValue, isSelected);
            }

            return dictionary;
        }
    }
}