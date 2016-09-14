namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// A <see cref="RecordAction"/> that has been raised within an <see cref="Report"/>.
    /// </summary>
    public class RecordAction : BaseAction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordAction"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        public RecordAction(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordAction"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected RecordAction()
        {
        }

        /// <summary>
        /// Gets or sets any comments raised against the action during a meeting.
        /// </summary>
        public string Comments { get; set; }

        /// <summary>
        /// Gets the <see cref="Meeting"/> the action was raised at.
        /// </summary>
        public override Meeting Meeting => ReportAgendaItem.Report_Section_Header.Report.Meeting;

        /// <summary>
        /// Gets or sets the status of the action.
        /// </summary>
        public DiscussionStatus Status { get; set; }
            = DiscussionStatus.NotDiscussed;

        /// <summary>
        /// Gets or sets the <see cref="AgendaItemElementState"/> of the action.
        /// </summary>
        public AgendaItemElementState State { get; set; }
            = AgendaItemElementState.Open;

        /// <summary>
        /// Gets or sets the <see cref="ReportAgendaItem"/> the action was raised against.
        /// </summary>
        public virtual ReportAgendaItem ReportAgendaItem { get; set; }
    }
}
