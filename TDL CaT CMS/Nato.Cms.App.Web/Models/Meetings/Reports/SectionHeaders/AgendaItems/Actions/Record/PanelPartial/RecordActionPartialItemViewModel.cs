using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.PanelPartial
{
    /// <summary>
    /// View model for an individual <see cref="RecordAction"/> within a <see cref="RecordActionPartialViewModel"/>.
    /// </summary>
    public class RecordActionPartialItemViewModel : BaseActionPartialItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionPartialItemViewModel"/> class.
        /// </summary>
        /// <param name="recordAction">Domain model to be represented.</param>
        public RecordActionPartialItemViewModel(RecordAction recordAction)
            : base(recordAction, recordAction.RecordActionItem != null)
        {
            State = recordAction.State;
            Status = recordAction.Status;
            if (!recordAction.InheritMeetingsSecurity)
            {
                UsingExplicitSecurity = true;
            }
        }

        /// <summary>
        /// Gets the current state of the item.
        /// </summary>
        public AgendaItemElementState State { get; private set; }

        /// <summary>
        /// Gets the current status of the item.
        /// </summary>
        public DiscussionStatus Status { get; private set; }
    }
}