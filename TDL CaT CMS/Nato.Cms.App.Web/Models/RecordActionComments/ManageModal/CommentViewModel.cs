using System;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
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
            Comment = GetCommentDisplayText(comment);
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

        /// <summary>
        /// Gets the text to display for a comment.
        /// </summary>
        /// <param name="comment">The comment to get the display text for.</param>
        /// <returns>Display text for the comment.</returns>
        private static string GetCommentDisplayText(RecordActionComment comment)
        {
            var commentDisplayText = comment.Comment;

            if (comment.RecordActionItem != null)
            {
                var isNewActionItem = comment.RecordActionItemState == AgendaItemElementState.Open
                    && comment.RecordActionItem.IsInitialRaising;
                var actionItemPrefix = isNewActionItem ? "new" : string.Empty;
                var actionItemStatus = "CLOSED";
                if (comment.RecordActionItemState == AgendaItemElementState.Open)
                {
                    actionItemStatus = isNewActionItem ? "ESTABLISHED" : "REOPENED";
                }

                commentDisplayText =
                    $"agreed {actionItemPrefix} {comment.RecordActionItem.Meeting.Group.Name}" +
                    $" Action Item {comment.RecordActionItem.FormattedNumber} to be {actionItemStatus}";
            }

            return commentDisplayText;
        }
    }
}