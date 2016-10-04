using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Agenda.NewModal
{
    /// <summary>
    /// View model for creating new <see cref="AgendaReference"/>.
    /// </summary>
    public class NewAgendaReferenceViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NewAgendaReferenceViewModel"/> class.
        /// </summary>
        /// <param name="agendaItemRaisingAgainst">
        /// <see cref="AgendaItem"/> the new reference will be raised against.
        /// </param>
        public NewAgendaReferenceViewModel(AgendaItem agendaItemRaisingAgainst)
        {
            if (agendaItemRaisingAgainst == null)
            {
                throw new ArgumentNullException(nameof(agendaItemRaisingAgainst));
            }

            AgendaItemId = agendaItemRaisingAgainst.Id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NewAgendaReferenceViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public NewAgendaReferenceViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the ID of the <see cref="AgendaItem"/> that the reference will be raised against.
        /// </summary>
        [Required]
        public int AgendaItemId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="Revision"/> that will be referenced.
        /// </summary>
        [Required]
        public int? RevisionId { get; set; }
    }
}
