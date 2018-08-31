using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// A comment for a <see cref="RecordAction"/>.
    /// </summary>
    public class RecordActionComment : DataStoreEntityBase, IPositionalEntity
    {
        /// <summary>
        /// Member variable for <see cref="Comment"/>.
        /// </summary>
        private string _comment;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionComment"/> class.
        /// </summary>
        /// <param name="id">Database ID for the item.</param>
        public RecordActionComment(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionComment"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected RecordActionComment()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="RecordAction"/> for the comment.
        /// </summary>
        public virtual RecordAction RecordAction { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="RecordActionItem"/> associated to the comment.
        /// </summary>
        public virtual RecordActionItem RecordActionItem { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="AgendaItemElementState"/> of the <see cref="RecordActionItem"/> when it was associated to the comment.
        /// </summary>
        public AgendaItemElementState RecordActionItemState { get; set; }
            = AgendaItemElementState.Open;

        /// <summary>
        /// Gets or sets the comment raised against the item during a meeting.
        /// </summary>
        public string Comment
        {
            get
            {
                return _comment;
            }

            set
            {
                var trimValue = value;
                // Check whether value is not null.
                if (value != null)
                {
                    // Ensure a non-blank value has been provided.
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        throw new ArgumentException($"{nameof(Comment)} cannot be empty.", nameof(Comment));
                    }

                    // Trim any white-space from the value.
                    trimValue = value.Trim();
                }

                _comment = trimValue;
            }
        }

        /// <summary>
        /// Gets the <see cref="Meeting"/> the comment was raised at.
        /// </summary>
        public Meeting Meeting => RecordAction.Meeting;

        /// <summary>
        /// Gets a value indicating whether the comment can be edited.
        /// </summary>
        public bool IsEditable => RecordActionItem == null;

        /// <summary>
        /// Gets or sets the position of the comment within the <see cref="RecordAction"/>.
        /// </summary>
        public int Position { get; set; }

        /// <summary>
        /// Gets the positional context (<see cref="RecordAction"/>) the comment belongs to.
        /// </summary>
        public IDataStoreEntity PositionContext => RecordAction;

        /// <summary>
        /// Gets or sets the row version used by EF for concurrency checks.
        /// </summary>
        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
