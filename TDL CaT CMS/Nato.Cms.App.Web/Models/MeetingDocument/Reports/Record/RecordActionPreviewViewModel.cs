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
    public class RecordActionPreviewViewModel : BaseActionPreviewViewModel<RecordAction>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionPreviewViewModel"/> class.
        /// </summary>
        /// <param name="recordAction"><see cref="RecordAction"/> to represent.</param>
        public RecordActionPreviewViewModel(RecordAction recordAction)
            : base(recordAction)
        {
            Closed = recordAction.State == AgendaItemElementState.Closed;
            ToBeRevisited = recordAction.Status == DiscussionStatus.ToBeRevisited;
            Discussed = recordAction.Discussed;
            Retained =
                recordAction.Discussed &&
                recordAction.RecordActionItem != null &&
                recordAction.RecordActionItem.State == AgendaItemElementState.Open;

            if (recordAction.RecordActionItem != null)
            {
                ActionItem = new RecordActionItemPreviewViewModel(recordAction.RecordActionItem);
            }

            Comments = recordAction.Comments.Select(comment => new RecordActionCommentPreviewViewModel(comment));
        }

        /// <summary>
        /// Gets a value indicating whether the action is closed.
        /// </summary>
        public bool Closed { get; }

        /// <summary>
        /// Gets a value indicating whether the action is to be revisited.
        /// </summary>
        public bool ToBeRevisited { get; }

        /// <summary>
        /// Gets a value indicating whether the action has been discussed.
        /// </summary>
        public bool Discussed { get; }
        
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
    }
}