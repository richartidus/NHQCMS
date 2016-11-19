namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// Object representation of a Reference.
    /// A Reference belongs to an Agenda Item.
    /// </summary>
    public class RecordReference : BaseReference
    {
        /// <summary>
        /// Member variable for <see cref="Comments"/>.
        /// </summary>
        private string _comments;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordReference"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        public RecordReference(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordReference"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected RecordReference()
        {
        }

        /// <summary>
        /// Gets or sets any comments raised against the reference during a meeting.
        /// </summary>
        /// <remarks>Null if no comments have been provided.</remarks>
        public string Comments
        {
            get
            {
                return _comments;
            }

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    // Set value to null if white space (since no comment was specified).
                    value = null;
                }
                else
                {
                    // A value was provided, trim any trailing white space.
                    value = value.Trim();
                }

                _comments = value;
            }
        }

        /// <summary>
        /// Gets or sets the <see cref="AgendaItemElementState"/> of the reference.
        /// </summary>
        public AgendaItemElementState State { get; set; }
            = AgendaItemElementState.Open;

        /// <summary>
        /// Gets the <see cref="Meeting"/> the reference was added to.
        /// </summary>
        public override Meeting Meeting => RecordAgendaItem.Report_Section_Header.Report.Meeting;

        /// <summary>
        /// Gets or sets the <see cref="ReportAgendaItem"/> the reference was added to.
        /// </summary>
        public virtual ReportAgendaItem RecordAgendaItem { get; set; }

        /// <summary>
        /// Gets the positional context (<see cref="ReportAgendaItem"/>) the reference belongs to.
        /// </summary>
        public override IDataStoreEntity PositionContext => RecordAgendaItem;
    }
}
