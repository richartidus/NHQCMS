using System;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.UpdateModal
{
    /// <summary>
    /// View model for updating an <see cref="AgendaAction"/>.
    /// </summary>
    public class UpdateAgendaActionViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgendaActionViewModel"/> class.
        /// </summary>
        /// <param name="agendaAction">Action being updated.</param>
        public UpdateAgendaActionViewModel(AgendaAction agendaAction)
        {
            if (agendaAction == null)
            {
                throw new ArgumentNullException(nameof(agendaAction));
            }

            Id = agendaAction.Id;
            Description = agendaAction.Description;
            AgendaAgendaItemId = agendaAction.AgendaAgendaItem.Id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgendaActionViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public UpdateAgendaActionViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="AgendaAction"/> being edited.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Classification"/> of the action.
        /// </summary>
        [Display(Name = "Classification")]
        public int? ClassificationId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="SelectList"/> of classifications.
        /// </summary>
        public SelectList Classifications { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        public ReleasabilityEditorModel Releasability { get; set; }

        /// <summary>
        /// Gets or sets the description for the action.
        /// </summary>
        [Required]
        [MaxLength(BaseAction.DescriptionMaxLength, ErrorMessage = "The {0} field cannot exceed {1} characters.")]
        public string Description { get; set; }

        /// <summary>
        /// Gets the ID of the <see cref="AgendaAgendaItem"/> the action belongs to.
        /// </summary>
        public int AgendaAgendaItemId { get; }
    }
}
