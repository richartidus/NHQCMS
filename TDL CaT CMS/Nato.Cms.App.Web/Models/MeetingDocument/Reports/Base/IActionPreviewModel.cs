using System.Collections.Generic;
using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Record;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    /// <summary>
    /// Interface for models representing a <see cref="BaseAction"/> in a report.
    /// </summary>
    public interface IActionPreviewModel : IStyleableReportElement
    {
        int Id { get; }

        /// <summary>
        /// Gets the position of the action.
        /// </summary>
        int Position { get; }

        /// <summary>
        /// Gets the description of the action.
        /// </summary>
        string Description { get; }

        /// <summary>
        /// Gets the <see cref="BaseActionItem"/> details associated with the action.
        /// </summary>
        IActionItemPreviewModel ActionItem { get; }

        /// <summary>
        /// Gets a value indicating whether the action is retained.
        /// </summary>
        bool Retained { get; }

        /// <summary>
        /// Gets the details of comments associated with the action.
        /// </summary>
        IEnumerable<RecordActionCommentPreviewViewModel> Comments { get; }
    }
}
