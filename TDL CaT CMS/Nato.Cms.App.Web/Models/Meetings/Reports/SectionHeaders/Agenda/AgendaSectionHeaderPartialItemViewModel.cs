using System;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Agenda
{
    /// <summary>
    /// View model for an individual <see cref="AgendaSectionHeader"/> within a panel partial.
    /// </summary>
    public class AgendaSectionHeaderPartialItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaSectionHeaderPartialItemViewModel"/> class.
        /// </summary>
        /// <param name="agendaSectionHeader">Header the view model will represent.</param>
        public AgendaSectionHeaderPartialItemViewModel(AgendaSectionHeader agendaSectionHeader)
        {
            if (agendaSectionHeader == null)
            {
                throw new ArgumentNullException(nameof(agendaSectionHeader));
            }

            Id = agendaSectionHeader.Id;
            Position = agendaSectionHeader.Position;
            Name = agendaSectionHeader.Name;
        }

        /// <summary>
        /// Gets the database ID of the header.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the position for the item within the parent <see cref="Agenda"/>.
        /// </summary>
        public int Position { get; private set; }

        /// <summary>
        /// Gets the name of the header.
        /// </summary>
        public string Name { get; private set; }
    }
}
