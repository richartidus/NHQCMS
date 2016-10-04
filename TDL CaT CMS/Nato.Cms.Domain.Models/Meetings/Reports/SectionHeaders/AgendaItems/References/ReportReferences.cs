using System.ComponentModel.DataAnnotations.Schema;
using Nato.Cms.Domain.Models.MeetingManagement;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// Object representation of a Reference.
    /// A Reference belongs to an Agenda Item.
    /// </summary>
    public class ReportReference : BoldItem
    {
        protected ReportReference()
        {
        }

        public ReportReference(int Id = default(int))
            : base(Id)
        {
        }

        /// <summary>
        /// Order that the item should appear on the view.
        /// </summary>
        public int Order { get; set; }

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
        /// An Agenda Reference belongs to a agenda item.
        /// </summary>
        [ForeignKey("ReportAgendaItem")]
        public int ReportAgendaItemId { get; set; }

        /// <summary>
        /// The Id of the document that we want to reference.
        /// </summary>
        [ForeignKey("Revision")]
        public int RevisionId { get; set; }

        /// <summary>
        /// Object Link for <see cref="ReportAgendaItemId"/>.
        /// </summary>
        public virtual ReportAgendaItem ReportAgendaItem { get; set; }

        /// <summary>
        /// Object Link for <see cref="RevisionId"/>.
        /// </summary>
        public virtual Revision Revision { get; set; }
    }
}
