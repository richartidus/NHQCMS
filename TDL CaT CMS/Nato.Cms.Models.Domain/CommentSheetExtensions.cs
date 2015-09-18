using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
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

            //ternary operators required because if the comment sheet is in draft it needs to retrieve from a different method the
            //unpublished revision for sorting.
            return
                commentSheets.OrderByDescending(
                    c =>
                        c.GetLatestRevision() != null
                            ? c.GetLatestRevision().Meeting.End
                            : c.GetUnpublishedRevision().Meeting.End)
                            .ThenByDescending(c => c.GetLatestRevision() != null
                            ? c.GetLatestRevision().ApprovedDate
                            : c.GetUnpublishedRevision().ApprovedDate)
                            .ThenBy(c => c.Originator.Abbreviation);
        }
    }
}
