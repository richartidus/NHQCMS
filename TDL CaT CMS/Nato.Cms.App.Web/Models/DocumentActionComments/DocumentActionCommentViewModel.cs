using System;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.DocumentActionComments
{
    /// <summary>
    /// View model for viewing a <see cref="DocumentActionComment"/>.
    /// </summary>
    public class DocumentActionCommentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentActionCommentViewModel"/> class.
        /// </summary>
        public DocumentActionCommentViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="DocumentActionComment"/>.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="ImsDocument"/>.
        /// </summary>
        public int DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the Comment.
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// Gets or sets the Author of the comment.
        /// </summary>
        public User Author { get; set; }

        /// <summary>
        /// Gets or sets the time that the comment was submitted.
        /// </summary>
        public DateTime TimeSubmitted { get; set; }

        /// <summary>
        /// Gets a string version of the TimeSubmitted to convert to Zulu time.
        /// </summary>
        public string TimeSubmittedString
        {
            get
            {
                return (TimeSubmitted.ToString() + "Z");
            }
        }
    }
}