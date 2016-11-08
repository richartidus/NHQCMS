using System;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders
{
    /// <summary>
    /// A comment for an item.
    /// </summary>
    public abstract class BaseComment : DataStoreEntityBase
    {
        /// <summary>
        /// Member variable for <see cref="Comment"/>.
        /// </summary>
        private string _comment;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseComment"/> class.
        /// </summary>
        /// <param name="id">Database ID for the item.</param>
        public BaseComment(int id = default(int))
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
    }
}
