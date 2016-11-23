using System.Collections.Generic;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.Domain.Models.Meetings.Reports
{
    /// <summary>
    /// Represents a <see cref="Meeting"/> agenda.
    /// </summary>
    public class Agenda : DataStoreEntityBase
    {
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
    }
}
