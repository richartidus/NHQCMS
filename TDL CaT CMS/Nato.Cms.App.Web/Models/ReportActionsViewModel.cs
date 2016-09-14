using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// This View-Model is used when transferring data from one model to another.
    /// Specifically, An Agenda Meeting to a Meeting Report.
    ///
    /// This View model is contained within the <see cref="AgendaItemViewModel"/>.
    /// </summary>
    public class ReportActionsViewModel
    {
        /// <summary>
        /// The unique identifier for the object.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The order in which the action should appear relative to the other Action items.
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// Whether the item is striked through or not.
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// The Id (FK) that the Action belongs to.
        /// </summary>
        public int ReportAgendaItemId { get; set; }

        /// <summary>
        /// The status of the Action for the Record of Meeting.
        /// </summary>
        public DiscussionStatus Status { get; set; }

        /// <summary>
        /// Long description of the action as shown on the view.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// If this is true, then the Action will be allowed to carry over in to a new meetings Agenda.
        /// </summary>
        public bool NextAgenda { get; set; }
    }
}
