using System;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a DocumentActionComment in the system.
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
        /// Gets or sets the <see cref="ImsDocument"/> that the comment is for.
        /// </summary>
        public virtual ImsDocument Document { get; set; }

        /// <summary>
        /// Gets or sets the body of the comment.
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// Gets or sets the Date and time that the comment was posted.
        /// </summary>
        public DateTime TimeSubmitted { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="User"/> that posted the comment.
        /// </summary>
        public virtual User Author { get; set; }
    }
}
