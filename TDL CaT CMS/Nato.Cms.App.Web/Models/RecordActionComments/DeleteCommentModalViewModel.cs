using System;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.RecordActionComments
{
    /// <summary>
    /// View model for deleting a <see cref="RecordActionComment"/> from a comment management modal.
    /// </summary>
    public class DeleteCommentModalViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteCommentModalViewModel"/> class.
        /// </summary>
        /// <param name="comment">Comment to delete.</param>
        public DeleteCommentModalViewModel(RecordActionComment comment)
        {
            if (comment == null)
            {
                throw new ArgumentNullException(nameof(comment));
            }

            if (comment.IsEditable == false)
            {
                throw new NonEditableCommentException(comment);
            }

            Id = comment.Id;
            Comment = comment.Comment;
            ActionId = comment.RecordAction.Id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteCommentModalViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public DeleteCommentModalViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the ID of the comment being deleted.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets the text of the comment.
        /// </summary>
        public string Comment { get; }

        /// <summary>
        /// Gets the ID of the <see cref="BaseAction"/> the comment was raised against.
        /// </summary>
        /// <remarks>Used in the cancel button to navigate back to the comment management modal.</remarks>
        public int ActionId { get; }
    }
}