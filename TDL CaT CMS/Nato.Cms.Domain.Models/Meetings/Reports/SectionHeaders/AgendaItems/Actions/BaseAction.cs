using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Interfaces;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Represents shared properties between all Actions.
    /// </summary>
    public abstract class BaseAction : BaseAgendaItemElement<BaseAction>, IPositionalEntity
    {
        /// <summary>
        /// Maximum length for the <see cref="Description"/> property.
        /// </summary>
        public const int DescriptionMaxLength = 256;

        /// <summary>
        /// Member variable for <see cref="Position"/>.
        /// </summary>
        private int _position;

        /// <summary>
        /// Member variable for <see cref="Description"/>.
        /// </summary>
        private string _description;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseAction"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        protected BaseAction(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseAction"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected BaseAction()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="Classification"/> of the <see cref="BaseAction"/>.
        /// </summary>
        public virtual Classification Classification { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Releasability"/> of the <see cref="BaseAction"/>.
        /// </summary>
        public virtual Releasability Releasability { get; set; }

        /// <summary>
        /// Gets or sets the position of the Action within the <see cref="AgendaAgendaItem"/>.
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
        /// Gets the positional context (agenda item) the action belongs to.
        /// </summary>
        public abstract IDataStoreEntity PositionContext { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the action will inherit the <see cref="Meeting"/>'s <see cref="Classification"/> and <see cref="Releasability"/>.
        /// </summary>
        public bool InheritMeetingsSecurity { get; set; }

        /// <summary>
        /// Gets or sets the description of the action.
        /// </summary>
        public string Description
        {
            get
            {
                return _description;
            }

            set
            {
                // Ensure a non-blank value has been provided.
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException($"{nameof(Description)} cannot be empty.", nameof(Description));
                }

                // Trim any white-space from the value.
                var trimValue = value.Trim();

                // Ensure value does not exceed the maximum length.
                if (trimValue.Length > DescriptionMaxLength)
                {
                    throw new ArgumentException(
                        $"{nameof(Description)} cannot exceed {DescriptionMaxLength} characters.",
                        nameof(Description));
                }

                _description = trimValue;
            }
        }

        /// <summary>
        /// Gets or sets the row version used by EF for concurrency checks.
        /// </summary>
        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
