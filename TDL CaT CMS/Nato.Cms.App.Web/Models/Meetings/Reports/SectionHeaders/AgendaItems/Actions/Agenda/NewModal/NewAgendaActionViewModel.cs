using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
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

        /// <summary>
        /// Gets or sets the <see cref="Classification"/> of the <see cref="AgendaAction"/>.
        /// </summary>
        [Required]
        public ClassificationEditorModel Classification { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Releasability"/> of the <see cref="AgendaAction"/>.
        /// </summary>
        [Required]
        public ReleasabilityEditorModel Releasability { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="AgendaAction"/> uses the <see cref="Meeting"/>'s <see cref="Classification"/> and <see cref="Releasability"/>.
        /// </summary>
        [DisplayName("Use Meeting's Classification and Releasability")]
        public bool UseMeetingsSecurityClassification { get; set; } = true;
    }
}
