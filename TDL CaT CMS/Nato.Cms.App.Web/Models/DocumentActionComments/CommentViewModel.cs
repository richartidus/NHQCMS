using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.DocumentActionComments
{
    /// <summary>
    /// View model for <see cref="DocumentActionComment"/>(s).
    /// </summary>
    public class CommentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CommentViewModel"/> class.
        /// </summary>
        public CommentViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="ImsDocument"/>.
        /// </summary>
        [Required]
        public int? DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the comment.
        /// </summary>
        [Required]
        [StringLength(DocumentActionComment.MaximumCommentLength)]
        public string Comment { get; set; }

        /// <summary>
        /// Gets or sets the comments of the <see cref="ImsDocument"/>.
        /// </summary>
        public List<DocumentActionCommentViewModel> DocumentComments { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="ImsDocument"/> is open to comments.
        /// </summary>
        public bool OpenForComments { get; set; }
    }
}