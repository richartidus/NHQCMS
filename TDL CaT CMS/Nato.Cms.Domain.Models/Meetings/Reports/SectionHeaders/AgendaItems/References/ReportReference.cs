namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// Object representation of a Reference.
    /// A Reference belongs to an Agenda Item.
    /// </summary>
    public class ReportReference : BaseReference
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReportReference"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        public ReportReference(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportReference"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected ReportReference()
        {
        }

        /// <summary>
        /// Displays the item as "Striked Through" on the view, and does not carry the item
        /// forward into the next Meeting Agenda (the Meeting Report is made from the Meeting Agenda).
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// Free text is for storing notes for a given section.
        /// </summary>
        public string FreeText { get; set; }

        /// <summary>
        /// Gets the <see cref="Meeting"/> the reference was added to.
        /// </summary>
        public override Meeting Meeting => RecordAgendaItem.Report_Section_Header.Report.Meeting;

        /// <summary>
        /// Gets or sets the <see cref="ReportAgendaItem"/> the reference was added to.
        /// </summary>
        public virtual ReportAgendaItem RecordAgendaItem { get; set; }
    }
}
