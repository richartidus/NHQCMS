using System;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders
{
    /// <summary>
    /// A comment for an item.
    /// </summary>
    public abstract class BaseComment : DataStoreEntityBase, IPositionalEntity
    {
        /// <summary>
        /// Member variable for <see cref="Comment"/>.
        /// </summary>
        private string _comment;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseComment"/> class.
        /// </summary>
        /// <param name="id">Database ID for the item.</param>
        protected BaseComment(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseComment"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected BaseComment()
        {
        }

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
                // Check whether value is not null.
                if (value != null)
                {
                    // Ensure a non-blank value has been provided.
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        throw new ArgumentException($"{nameof(Comment)} cannot be empty.", nameof(Comment));
                    }

                    // Trim any white-space from the value.
                    value = value.Trim();
                }

                _comment = value;
            }
        }

        /// <summary>
        /// Gets or sets the position of the comment within the <see cref="RecordAction"/>.
        /// </summary>
        public int Position { get; set; }

        /// <summary>
        /// Gets the positional context (entity the comment belongs to).
        /// </summary>
        public abstract IDataStoreEntity PositionContext { get; }
    }
}
