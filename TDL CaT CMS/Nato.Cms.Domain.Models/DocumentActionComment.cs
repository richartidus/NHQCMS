using System;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a <see cref="DocumentActionComment"/> in the system.
    /// </summary>
    public class DocumentActionComment : DataStoreEntityBase
    {
        /// <summary>
        /// The maximum length of the <see cref="Comment"/> property.
        /// </summary>
        public const int MaximumCommentLength = 254;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentActionComment"/> class.
        /// </summary>
        public DocumentActionComment()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentActionComment"/> class.
        /// </summary>
        /// <param name="id">The Id to set.</param>
        public DocumentActionComment(int id)
            : base(id)
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="ImsDocument"/> that the <see cref="DocumentActionComment"/> is for.
        /// </summary>
        public virtual ImsDocument Document { get; set; }

        /// <summary>
        /// Gets or sets the body of the <see cref="DocumentActionComment"/>.
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// Gets or sets the Date and time that the <see cref="DocumentActionComment"/> was posted.
        /// </summary>
        public DateTimeOffset TimeSubmitted { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="User"/> that posted the <see cref="DocumentActionComment"/>.
        /// </summary>
        public virtual User Author { get; set; }
    }
}
