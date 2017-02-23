using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Agenda.NewModal
{
    /// <summary>
    /// View model for creating new <see cref="AgendaSectionHeader"/>.
    /// </summary>
    public class NewAgendaSectionHeaderViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the <see cref="Agenda"/> that the header will be created on.
        /// </summary>
        [Required]
        public int AgendaId { get; set; }

        /// <summary>
        /// Gets or sets the name of the new header.
        /// </summary>
        [Required]
        public string Name { get; set; }
    }
}
