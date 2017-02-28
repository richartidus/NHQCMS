using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Record
{
    /// <summary>
    /// View model for <see cref="RecordAction"/>s shown in a <see cref="Record"/> preview.
    /// </summary>
    public class RecordActionPreviewViewModel : BaseActionPreviewViewModel<RecordAction>, IStyleableReportElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionPreviewViewModel"/> class.
        /// </summary>
        /// <param name="recordAction"><see cref="RecordAction"/> to represent.</param>
        public RecordActionPreviewViewModel(RecordAction recordAction)
            : base(recordAction)
        {
            Retained =
                recordAction.Discussed &&
                recordAction.RecordActionItem != null &&
                recordAction.RecordActionItem.State == AgendaItemElementState.Open;

            if (recordAction.RecordActionItem != null)
            {
                ActionItem = new RecordActionItemPreviewViewModel(recordAction.RecordActionItem);
            }

            Comments = recordAction.Comments.Select(comment => new RecordActionCommentPreviewViewModel(comment));

            Styles |= ReportStyle.Bold;
            if (recordAction.State == AgendaItemElementState.Closed)
            {
                Styles |= ReportStyle.Closed;
            }

            if (recordAction.Status == DiscussionStatus.ToBeRevisited)
            {
                Styles |= ReportStyle.Revisited;
            }

            if (recordAction.Discussed)
            {
                Styles |= ReportStyle.Discussed;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the action is retained.
        /// </summary>
        public bool Retained { get; }

        /// <summary>
        /// Gets the details of the <see cref="RecordActionItem"/> associated with the action.
        /// </summary>
        public RecordActionItemPreviewViewModel ActionItem { get; }

        /// <summary>
        /// Gets the details of comments associated with the action.
        /// </summary>
        public IEnumerable<RecordActionCommentPreviewViewModel> Comments { get; }

        /// <summary>
        /// Gets the styles to apply to the element.
        /// </summary>
        public ReportStyle Styles { get; }
    }
}