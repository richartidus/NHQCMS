using System.Collections.Generic;
using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base;
using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Record;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Agenda
{
    /// <summary>
    /// View model for <see cref="AgendaAction"/>s shown in an <see cref="Agenda"/> preview.
    /// </summary>
    public class AgendaActionPreviewViewModel : BaseActionPreviewViewModel<AgendaAction>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaActionPreviewViewModel"/> class.
        /// </summary>
        /// <param name="agendaAction"><see cref="AgendaAction"/> to represent.</param>
        public AgendaActionPreviewViewModel(AgendaAction agendaAction)
            : base(agendaAction)
        {
            if (agendaAction.AgendaActionItem != null)
            {
                ActionItem = new AgendaActionItemPreviewViewModel(agendaAction.AgendaActionItem);
            }
        }

        /// <summary>
        /// Gets a value indicating whether the action is retained.
        /// </summary>
        /// <remarks>This is always false, agenda actions cannot be retained.</remarks>
        public override bool Retained => false;

        /// <summary>
        /// Gets the details of comments associated with the action.
        /// </summary>
        /// <remarks>This is always an empty list, agenda actions cannot have comments.</remarks>
        public override IEnumerable<RecordActionCommentPreviewViewModel> Comments
            => new List<RecordActionCommentPreviewViewModel>();
    }
}