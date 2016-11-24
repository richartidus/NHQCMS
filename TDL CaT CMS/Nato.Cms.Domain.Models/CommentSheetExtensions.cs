using System.Collections.Generic;
using System.Linq;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Contains extensions for the comment sheet class
    /// </summary>
    public static class CommentSheetExtensions
    {
        /// <summary>
        /// Orders the comment sheets with the latest first.
        /// </summary>
        /// <param name="commentSheets">Comment sheets to order</param>
        /// <returns></returns>
        public static IEnumerable<CommentSheet> OrderCommentSheets(this IEnumerable<CommentSheet> commentSheets)
        {
            // ternary operators required because if the comment sheet is in draft it needs to retrieve from a different method the
            // unpublished revision for sorting.
            return
                commentSheets.OrderByDescending(
                    c =>
                        c.GetLatestPublishedRevision() != null
                            ? c.GetLatestPublishedRevision().Meeting.End
                            : c.GetUnpublishedRevision()?.Meeting.End)
                    .ThenByDescending(
                        c => c.GetLatestPublishedRevision() != null
                            ? c.GetLatestPublishedRevision().ApprovedDate
                            : c.GetUnpublishedRevision()?.ApprovedDate)
                    .ThenBy(c => c.Originator.Abbreviation);
        }
    }
}
