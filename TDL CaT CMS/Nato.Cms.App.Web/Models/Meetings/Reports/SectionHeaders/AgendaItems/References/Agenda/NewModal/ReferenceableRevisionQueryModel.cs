using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Agenda.NewModal
{
    /// <summary>
    /// View model for querying a list of <see cref="Revision"/>s that can be used within
    /// <see cref="AgendaReference"/>.
    /// </summary>
    public class ReferenceableRevisionQueryModel
    {
        /// <summary>
        /// Gets or sets the ID of the <see cref="AgendaItem"/> that the reference will be raised against.
        /// </summary>
        [Required]
        public int? AgendaAgendaItemId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="Group"/> to filter <see cref="Revision"/>s by.
        /// </summary>
        [Required]
        public int? GroupId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="DocumentType"/> to filter <see cref="Revision"/>s by.
        /// </summary>
        [Required]
        public int? DocumentTypeId { get; set; }
    }
}
