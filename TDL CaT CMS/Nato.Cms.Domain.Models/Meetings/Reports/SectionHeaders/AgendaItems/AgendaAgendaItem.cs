using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// A <see cref="AgendaAgendaItem"/> that has been raised within an <see cref="AgendaSectionHeader"/>.
    /// </summary>
    public class AgendaAgendaItem : DataStoreEntityBase, IAgendaModel
    {
        /// <summary>
        /// <see cref="BaseReference.Position"/>/<see cref="BaseAction.Position"/> to use for the first
        /// <see cref="AgendaReference"/>/<see cref="AgendaAction"/> added to <see cref="AgendaAgendaItem"/>.
        /// </summary>
        public const int StartingActionReferencePosition = 1;

        /// <summary>
        /// Member variable for <see cref="Position"/>.
        /// </summary>
        private int _position;

        /// <summary>
        /// Member variable for <see cref="Name"/>
        /// </summary>
        private string _name;

        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaAgendaItem"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        public AgendaAgendaItem(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaAgendaItem"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected AgendaAgendaItem()
        {
        }

        /// <summary>
        /// Gets or sets the position of the <see cref="AgendaAgendaItem"/> within the <see cref="AgendaSectionHeader"/>.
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
                value = value.Trim();

                _name = value;
            }
        }

        /// <summary>
        /// Allows us to access the Section Headers Foreign Key.
        /// </summary>
        [ForeignKey("Section_Header")]
        public int SectionHeaderId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="AgendaSectionHeader"/> the <see cref="AgendaAgendaItem"/> was raised against.
        /// </summary>
        public virtual AgendaSectionHeader Section_Header { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="AgendaReference"/>s associated to the <see cref="AgendaAgendaItem"/>.
        /// </summary>
        public virtual ICollection<AgendaReference> References { get; set; }
            = new List<AgendaReference>();

        /// <summary>
        /// Gets or sets the <see cref="AgendaAction"/>s associated to the <see cref="AgendaAgendaItem"/>.
        /// </summary>
        public virtual ICollection<AgendaAction> MeetingActions { get; set; }
            = new List<AgendaAction>();

        /// <summary>
        /// Gets or sets the <see cref="AgendaActionItem"/>s associated to the <see cref="AgendaAgendaItem"/>.
        /// </summary>
        public virtual ICollection<AgendaActionItem> AgendaActionItems { get; set; }
            = new List<AgendaActionItem>();

        /// <summary>
        /// Gets the next <see cref="BaseAction.Position"/> for a new action being added to
        /// <see cref="MeetingActions"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="AgendaAction"/> within this item.</returns>
        public int GetNextActionPosition()
        {
            var nextActionPosition = StartingActionReferencePosition;

            if (MeetingActions.Any())
            {
                nextActionPosition = MeetingActions.Max(agendaAction => agendaAction.Position) + 1;
            }

            return nextActionPosition;
        }

        /// <summary>
        /// Gets the next <see cref="BaseReference.Position"/> for a new reference being added to
        /// <see cref="References"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="AgendaReference"/> within this item.</returns>
        public int GetNextReferencePosition()
        {
            var nextReferencePosition = StartingActionReferencePosition;

            if (References.Any())
            {
                nextReferencePosition = References.Max(agendaReference => agendaReference.Position) + 1;
            }

            return nextReferencePosition;
        }
    }
}
