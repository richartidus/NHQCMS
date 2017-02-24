using System;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Record
{
    /// <summary>
    /// View model for an individual <see cref="RecordSectionHeader"/> within a panel partial.
    /// </summary>
    public class RecordSectionHeaderPartialItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordSectionHeaderPartialItemViewModel"/> class.
        /// </summary>
        /// <param name="recordSectionHeader">Header the view model will represent.</param>
        public RecordSectionHeaderPartialItemViewModel(RecordSectionHeader recordSectionHeader)
        {
            if (recordSectionHeader == null)
            {
                throw new ArgumentNullException(nameof(recordSectionHeader));
            }

            Id = recordSectionHeader.Id;
            Position = recordSectionHeader.Position;
            Name = recordSectionHeader.Name;
        }

        /// <summary>
        /// Gets the database ID of the header.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the position for the item within the parent <see cref="Record"/>.
        /// </summary>
        public int Position { get; private set; }

        /// <summary>
        /// Gets the name of the header.
        /// </summary>
        public string Name { get; private set; }
    }
}
