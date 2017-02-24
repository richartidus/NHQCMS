using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders
{
    /// <summary>
    /// A <see cref="AgendaSectionHeader"/> that has been raised within an <see cref="Agenda"/>.
    /// </summary>
    public class AgendaSectionHeader : DataStoreEntityBase, IPositionalEntity
    {
        /// <summary>
        /// <see cref="AgendaAgendaItem.Position"/> to use for the first <see cref="AgendaAgendaItem"/> added to
        /// <see cref="AgendaAgendaItems"/>.
        /// </summary>
        public const int StartingAgendaItemPosition = 1;

        /// <summary>
        /// Member variable for <see cref="Position"/>.
        /// </summary>
        private int _position;

        /// <summary>
        /// Member variable for <see cref="Name"/>
        /// </summary>
        private string _name;

        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaSectionHeader"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        public AgendaSectionHeader(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaSectionHeader"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected AgendaSectionHeader()
        {
        }

        /// <summary>
        /// Gets or sets the position of the <see cref="AgendaSectionHeader"/> within the <see cref="Agenda"/>.
        /// </summary>
        public int Position
        {
            get
            {
                return _position;
            }

            set
            {
                if (value <= 0)
                {
                    throw new ModelInvalidException(
                        nameof(Position),
                        $"{nameof(Position)} must be a positive non-zero number.");
                }

                _position = value;
            }
        }

        /// <summary>
        /// Gets the positional context (<see cref="Agenda"/>) the header belongs to.
        /// </summary>
        public IDataStoreEntity PositionContext => Agenda;

        /// <summary>
        /// Gets or sets the name of the <see cref="AgendaSectionHeader"/>.
        /// </summary>
        public string Name
        {
            get
            {
                return _name;
            }

            set
            {
                // Ensure a non-blank value has been provided.
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException($"{nameof(Name)} cannot be empty.", nameof(Name));
                }

                // Trim any white-space from the value.
                value = value.Trim();

                _name = value;
            }
        }

        /// <summary>
        /// Gets or sets the <see cref="Agenda"/> the <see cref="AgendaSectionHeader"/> was raised against.
        /// </summary>
        public virtual Agenda Agenda { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="AgendaAgendaItem"/>s associated to the <see cref="AgendaSectionHeader"/>.
        /// </summary>
        public virtual ICollection<AgendaAgendaItem> AgendaAgendaItems { get; set; }
            = new List<AgendaAgendaItem>();

        /// <summary>
        /// Gets the next <see cref="AgendaAgendaItem.Position"/> for a new item being added to
        /// <see cref="AgendaAgendaItems"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="AgendaAgendaItem"/> within this header.</returns>
        public int GetNextAgendaItemPosition()
        {
            var nextAgendaItemPosition = StartingAgendaItemPosition;

            if (AgendaAgendaItems.Any())
            {
                nextAgendaItemPosition = AgendaAgendaItems.Max(agendaItem => agendaItem.Position) + 1;
            }

            return nextAgendaItemPosition;
        }
    }
}
