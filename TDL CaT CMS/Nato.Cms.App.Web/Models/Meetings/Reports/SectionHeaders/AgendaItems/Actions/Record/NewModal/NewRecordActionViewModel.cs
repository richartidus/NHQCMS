using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.NewModal
{
    /// <summary>
    /// View model for creating new <see cref="RecordAction"/>
    /// </summary>
    public class NewRecordActionViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NewRecordActionViewModel"/> class.
        /// </summary>
        /// <param name="itemRaisingAgainst">
        /// <see cref="RecordAgendaItem"/> the new action will be raised against.
        /// </param>
        public NewRecordActionViewModel(RecordAgendaItem itemRaisingAgainst)
        {
            if (itemRaisingAgainst == null)
            {
                throw new ArgumentNullException(nameof(itemRaisingAgainst));
            }

            RecordAgendaItemId = itemRaisingAgainst.Id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NewRecordActionViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public NewRecordActionViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the ID of the <see cref="RecordAgendaItem"/> that the action will be raised against.
        /// </summary>
        [Required]
        public int RecordAgendaItemId { get; set; }

        /// <summary>
        /// Gets or sets the description of the new action.
        /// </summary>
        [Required]
        [MaxLength(BaseAction.DescriptionMaxLength, ErrorMessage = "The {0} field cannot exceed {1} characters.")]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Classification"/> of the model.
        /// </summary>
        [Required]
        public ClassificationEditorModel Classification { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Releasability"/> of model.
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
