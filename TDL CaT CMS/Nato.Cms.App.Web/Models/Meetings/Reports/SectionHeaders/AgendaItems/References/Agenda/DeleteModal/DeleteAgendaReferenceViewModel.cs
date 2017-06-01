using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Agenda.DeleteModal
{
    /// <summary>
    /// View model for deleting an <see cref="AgendaReference"/>.
    /// </summary>
    public class DeleteAgendaReferenceViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteAgendaReferenceViewModel"/> class.
        /// </summary>
        /// <param name="agendaReference">Item the user is attempting to delete.</param>
        public DeleteAgendaReferenceViewModel(AgendaReference agendaReference)
        {
            Id = agendaReference.Id;
            DocumentNumberForRevision = agendaReference.Revision.DocumentNumberForRevision;
            AgendaAgendaItemId = agendaReference.AgendaAgendaItem.Id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteAgendaReferenceViewModel"/> class.
        /// </summary>
        /// <remarks>Constructor used for MVC model binding.</remarks>
        public DeleteAgendaReferenceViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="AgendaReference"/> being deleted.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets the document number of the revision.
        /// </summary>
        [DisplayName("Revision")]
        public string DocumentNumberForRevision { get; private set; }

        /// <summary>
        /// Gets the ID of the <see cref="AgendaAgendaItem"/> the reference belongs to.
        /// </summary>
        public int AgendaAgendaItemId { get; }
    }
}
