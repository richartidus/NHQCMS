using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Record
{
    /// <summary>
    /// View model for <see cref="RecordActionComment"/>s shown in a <see cref="Record"/> preview.
    /// </summary>
    public class RecordActionCommentPreviewViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionCommentPreviewViewModel"/> class.
        /// </summary>
        /// <param name="comment"><see cref="RecordActionComment"/> to represent.</param>
        public RecordActionCommentPreviewViewModel(RecordActionComment comment)
        {
            Position = comment.Position;
            Comment = comment.Comment;

            if (comment.RecordActionItem != null)
            {
                ActionItem = new CommentActionItemPreviewViewModel(comment.RecordActionItem);
                ActionItemOpened = comment.RecordActionItemState == AgendaItemElementState.Open;
            }
        }

        /// <summary>
        /// Gets the position of the item.
        /// </summary>
        public int Position { get; }

        /// <summary>
        /// Gets the comment of the item.
        /// </summary>
        public string Comment { get; }

        /// <summary>
        /// Gets the details of the associated item with the comment.
        /// </summary>
        public CommentActionItemPreviewViewModel ActionItem { get; }

        /// <summary>
        /// Gets a value indicating whether the item was open when it was associated to the comment.
        /// </summary>
        public bool ActionItemOpened { get; }
    }
}
