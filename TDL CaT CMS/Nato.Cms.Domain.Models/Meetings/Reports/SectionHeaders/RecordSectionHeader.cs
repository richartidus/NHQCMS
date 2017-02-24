using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders
{
    /// <summary>
    /// A <see cref="RecordSectionHeader"/> that has been raised within an <see cref="Reports.Record"/>.
    /// </summary>
    public class RecordSectionHeader : DataStoreEntityBase, IPositionalEntity
    {
        /// <summary>
        /// <see cref="RecordAgendaItem.Position"/> to use for the first <see cref="RecordAgendaItem"/> added to
        /// <see cref="RecordAgendaItems"/>.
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
        /// Initializes a new instance of the <see cref="RecordSectionHeader"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        public RecordSectionHeader(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordSectionHeader"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected RecordSectionHeader()
        {
        }

        /// <summary>
        /// Gets or sets the position of the <see cref="RecordSectionHeader"/> within the <see cref="Reports.Record"/>.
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
        /// Gets the positional context (<see cref="Record"/>) the header belongs to.
        /// </summary>
        public IDataStoreEntity PositionContext => Record;

        /// <summary>
        /// Gets or sets the name of the <see cref="RecordSectionHeader"/>.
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
        /// Gets or sets the <see cref="AgendaItemElementState"/> of the reference.
        /// </summary>
        public AgendaItemElementState State { get; set; }
            = AgendaItemElementState.Open;

        /// <summary>
        /// Gets or sets the <see cref="Record"/> the <see cref="RecordSectionHeader"/> was raised against.
        /// </summary>
        public virtual Record Record { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="RecordAgendaItem"/>s associated to the <see cref="RecordSectionHeader"/>.
        /// </summary>
        public virtual ICollection<RecordAgendaItem> RecordAgendaItems { get; set; }
            = new List<RecordAgendaItem>();

        /// <summary>
        /// Gets a value indicating whether all <see cref="RecordAgendaItem"/>s have been discussed.
        /// </summary>
        public bool AllDiscussed => RecordAgendaItems.All(recordAgendaItem => recordAgendaItem.AllDiscussed);

        /// <summary>
        /// Gets the next <see cref="RecordAgendaItem.Position"/> for a new item being added to
        /// <see cref="RecordAgendaItems"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="RecordAgendaItem"/> within this header.</returns>
        public int GetNextAgendaItemPosition()
        {
            var nextAgendaItemPosition = StartingAgendaItemPosition;

            if (RecordAgendaItems.Any())
            {
                nextAgendaItemPosition = RecordAgendaItems.Max(agendaItem => agendaItem.Position) + 1;
            }

            return nextAgendaItemPosition;
        }
    }
}
