using System;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.RecordActionComments.ManageModal
{
    /// <summary>
    /// View model for a <see cref="RecordActionComment"/>.
    /// </summary>
    public class CommentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CommentViewModel"/> class.
        /// </summary>
        /// <param name="comment">Comment this model will represent.</param>
        public CommentViewModel(RecordActionComment comment)
        {
            if (comment == null)
            {
                throw new ArgumentNullException(nameof(comment));
            }

            Id = comment.Id;
            Position = comment.Position;
            Comment = comment.Comment;
            IsEditable = comment.RecordActionItem == null;
        }

        /// <summary>
        /// Gets the ID of the comment.
        /// </summary>
        public int Id { get; }

        /// <summary>
        /// Gets the position of the comment.
        /// </summary>
        public int Position { get; }

        /// <summary>
        /// Gets the content of the comment.
        /// </summary>
        public string Comment { get; }

        /// <summary>
        /// Gets a value indicating whether the comment can be edited.
        /// </summary>
        /// <remarks>The position of a comment can always be edited, regardless of this value.</remarks>
        public bool IsEditable { get; }
    }
}