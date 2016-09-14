using System.ComponentModel.DataAnnotations.Schema;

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
        /// Marks this Report object as able to be striked through.
        /// </summary>
        public bool IsDeleted { get; set; }

        public override Meeting Meeting => ReportAgendaItem.Report_Section_Header.Report.Meeting;

        /// <summary>
        /// Free text is for storing notes for a given section.
        /// </summary>
        public string FreeText { get; set; }

        /// <summary>
        /// The Status for the Record of Meetings Action.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// If this is checked, the item will be added to the next meeting agenda.
        /// </summary>
        public bool AddToNextAgenda { get; set; }

        /// <summary>
        /// Foreign key - Action belongs to a Report Agenda Item.
        /// </summary>
        [ForeignKey("ReportAgendaItem")]
        public int ReportAgendaItemId { get; set; }

        /// <summary>
        /// Object link for <see cref="ReportAgendaItemId"/>
        /// </summary>
        public virtual ReportAgendaItem ReportAgendaItem { get; set; }

        /// <summary>
        /// Gets a value indicating whether item has been discussed.
        /// </summary>
        public bool Discussed => Status == "Discussed";
    }
}
