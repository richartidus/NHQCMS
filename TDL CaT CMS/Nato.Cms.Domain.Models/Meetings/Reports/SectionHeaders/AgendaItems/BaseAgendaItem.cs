using System;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Interfaces;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems
{
    public abstract class BaseAgendaItem : DataStoreEntityBase, IScopedPositionalEntity
    {
        /// <summary>
        /// Member variable for <see cref="Position"/>.
        /// </summary>
        private int _position;

        /// <summary>
        /// Member variable for <see cref="Name"/>
        /// </summary>
        private string _name;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseAgendaItem"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        protected BaseAgendaItem(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseAgendaItem"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected BaseAgendaItem()
        {
        }

        /// <summary>
        /// Gets or sets the position of the <see cref="BaseAgendaItem"/> within the <see cref="BaseSectionHeader"/>.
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
        /// Gets the positional scope (<see cref="AgendaSectionHeader"/>) the reference belongs to.
        /// </summary>
        public abstract IDataStoreEntity PositionScope { get; }

        /// <summary>
        /// Gets or sets the name of the <see cref="AgendaAgendaItem"/>.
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
                var trimValue = value.Trim();

                _name = trimValue;
            }
        }
    }
}
