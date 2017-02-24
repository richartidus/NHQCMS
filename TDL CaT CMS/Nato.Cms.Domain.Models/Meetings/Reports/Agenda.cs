using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.Domain.Models.Meetings.Reports
{
    /// <summary>
    /// Represents a <see cref="Meeting"/> agenda.
    /// </summary>
    public class Agenda : DataStoreEntityBase
    {
        /// <summary>
        /// <see cref="AgendaSectionHeader.Position"/> to use for the first <see cref="AgendaSectionHeader"/> added to
        /// <see cref="AgendaSectionHeaders"/>.
        /// </summary>
        public const int StartingSectionHeaderPosition = 1;

        /// <summary>
        /// Initializes a new instance of the <see cref="Agenda"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        public Agenda(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Agenda"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected Agenda()
        {
        }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="Meeting"/> <see cref="Agenda"/> is closed.
        /// </summary>
        public bool IsClosed { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Meeting"/> for this <see cref="Agenda"/>.
        /// </summary>
        public virtual Meeting Meeting { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="AgendaSectionHeader"/>s associated to the <see cref="Agenda"/>.
        /// </summary>
        public virtual ICollection<AgendaSectionHeader> AgendaSectionHeaders { get; set; }
            = new List<AgendaSectionHeader>();

        /// <summary>
        /// Gets the next <see cref="AgendaSectionHeader.Position"/> for a new header being added to
        /// <see cref="AgendaSectionHeaders"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="AgendaSectionHeader"/> within this agenda.</returns>
        public int GetNextSectionHeaderPosition()
        {
            var nextSectionHeaderPosition = StartingSectionHeaderPosition;

            if (AgendaSectionHeaders.Any())
            {
                nextSectionHeaderPosition = AgendaSectionHeaders.Max(sectionHeader => sectionHeader.Position) + 1;
            }

            return nextSectionHeaderPosition;
        }
    }
}
