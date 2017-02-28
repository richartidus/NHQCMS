using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Record
{
    /// <summary>
    /// View model for <see cref="RecordAction"/>s shown in a <see cref="Record"/> preview.
    /// </summary>
    public class ActionPreviewViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActionPreviewViewModel"/> class.
        /// </summary>
        /// <param name="action"><see cref="RecordAction"/> to represent.</param>
        public ActionPreviewViewModel(RecordAction action)
        {
            Position = action.Position;
            Description = action.Description;
            Closed = action.State == AgendaItemElementState.Closed;
            ToBeRevisited = action.Status == DiscussionStatus.ToBeRevisited;
            Discussed = action.Discussed;

            if (action.RecordActionItem != null)
            {
                ActionItem = new ActionItemPreviewViewModel(action.RecordActionItem);
            }

            Comments = action.Comments.Select(comment => new ActionCommentPreviewViewModel(comment));
        }

        /// <summary>
        /// Gets the position of the action.
        /// </summary>
        public int Position { get; }

        /// <summary>
        /// Gets the description of the action.
        /// </summary>
        public string Description { get; }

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
        /// Gets the details of the <see cref="RecordActionItem"/> associated with the action.
        /// </summary>
        public ActionItemPreviewViewModel ActionItem { get; }

        /// <summary>
        /// Gets the details of comments associated with the action.
        /// </summary>
        public IEnumerable<ActionCommentPreviewViewModel> Comments { get; }
    }
}