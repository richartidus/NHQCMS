using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.NewModal
{
    /// <summary>
    /// View model for creating new <see cref="AgendaAction"/>
    /// </summary>
    public class NewAgendaActionViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NewAgendaActionViewModel"/> class.
        /// </summary>
        /// <param name="agendaItemRaisingAgainst">
        /// <see cref="AgendaAgendaItem"/> the new action will be raised against.
        /// </param>
        public NewAgendaActionViewModel(AgendaAgendaItem agendaItemRaisingAgainst)
        {
            if (agendaItemRaisingAgainst == null)
            {
                throw new ArgumentNullException(nameof(agendaItemRaisingAgainst));
            }

            AgendaItemId = agendaItemRaisingAgainst.Id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NewAgendaActionViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public NewAgendaActionViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the ID of the <see cref="AgendaAgendaItem"/> that the action will be raised against.
        /// </summary>
        [Required]
        public int AgendaItemId { get; set; }

        /// <summary>
        /// Gets or sets the description of the new action.
        /// </summary>
        [Required]
        [MaxLength(BaseAction.DescriptionMaxLength, ErrorMessage = "The {0} field cannot exceed {1} characters.")]
        public string Description { get; set; }
    }
}
