using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// View model for querying a list of <see cref="Revision"/>s that can be used as a reference.
    /// </summary>
    public class ReferenceableRevisionQueryModel
    {
        /// <summary>
        /// Gets or sets the ID of the entity that the reference will be raised against.
        /// </summary>
        [Required]
        public int? ContainingEntityId { get; set; }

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
