using System;
using Nato.Cms.Domain.Models.Exceptions;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Represents shared properties between all Actions.
    /// </summary>
    public abstract class BaseAction : DataStoreEntityBase
    {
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
        /// Gets or sets the position of the Action within the <see cref="AgendaItem"/>.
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

                // Trim any white-space and store the value.
                _description = value.Trim();
            }
        }

        /// <summary>
        /// Gets the <see cref="Meeting"/> this action belongs to.
        /// </summary>
        /// <remarks>
        /// Abstract since child classes navigate back to the <see cref="Meeting"/> in different ways.
        /// </remarks>
        public abstract Meeting Meeting { get; }

        /// <summary>
        /// Gets or sets the <see cref="BaseAction"/> that this action carried over.
        /// </summary>
        public virtual BaseAction CarriedOverFrom { get; set; }

        /// <summary>
        /// Gets a value indicating whether this instance of the item is the initial raising of the item.
        /// </summary>
        /// <remarks>
        /// Used to determine if this is the initial raising of the item (i.e. this is a newly raised item) or if the
        /// item is a copy of an item from an earlier item.
        /// </remarks>
        public bool IsInitialRaising => Meeting.Id == GetMeetingRaisedAt().Id;

        /// <summary>
        /// Gets or sets the <see cref="Meeting"/> the action was originally raised at.
        /// </summary>
        /// <returns><see cref="Meeting"/> originally raised at.</returns>
        public Meeting GetMeetingRaisedAt()
        {
            var meetingRaisedAt = Meeting;

            if (CarriedOverFrom != null)
            {
                meetingRaisedAt = CarriedOverFrom.GetMeetingRaisedAt();
            }

            return meetingRaisedAt;
        }
    }
}
