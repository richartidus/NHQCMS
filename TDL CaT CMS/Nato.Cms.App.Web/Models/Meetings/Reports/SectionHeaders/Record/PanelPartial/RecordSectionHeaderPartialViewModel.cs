using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Record.PanelPartial
{
    /// <summary>
    /// View model for the partial to manage <see cref="RecordSectionHeader"/>s within an <see cref="Record"/>.
    /// </summary>
    public class RecordSectionHeaderPartialViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordSectionHeaderPartialViewModel"/> class.
        /// </summary>
        /// <param name="record">
        /// The record that the <see cref="RecordSectionHeader"/>s belong to.
        /// </param>
        public RecordSectionHeaderPartialViewModel(Domain.Models.Meetings.Reports.Record record)
        {
            if (record == null)
            {
                throw new ArgumentNullException(nameof(record));
            }

            RecordId = record.Id;

            if (record.RecordSectionHeaders != null)
            {
                RecordSectionHeaders = record.RecordSectionHeaders
                    .Select(recordSectionHeader => new RecordSectionHeaderPartialItemViewModel(recordSectionHeader))
                    .OrderBy(recordSectionHeader => recordSectionHeader.Position);
            }
        }

        /// <summary>
        /// Gets the database ID of the parent <see cref="Record"/>.
        /// </summary>
        public int RecordId { get; private set; }

        /// <summary>
        /// Gets the list of view models that represent the list of <see cref="RecordSectionHeaders"/> that belong to
        /// the <see cref="Record"/>.
        /// </summary>
        public IEnumerable<RecordSectionHeaderPartialItemViewModel> RecordSectionHeaders { get; private set; }
    }
}