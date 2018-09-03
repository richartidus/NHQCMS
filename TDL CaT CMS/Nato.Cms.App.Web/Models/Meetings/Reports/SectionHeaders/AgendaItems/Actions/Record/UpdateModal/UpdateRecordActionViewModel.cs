using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.UpdateModal
{
    /// <summary>
    /// View model for updating an <see cref="RecordAction"/>.
    /// </summary>
    public class UpdateRecordActionViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRecordActionViewModel"/> class.
        /// </summary>
        /// <param name="recordAction">Action being updated.</param>
        public UpdateRecordActionViewModel(RecordAction recordAction)
        {
            if (recordAction == null)
            {
                throw new ArgumentNullException(nameof(recordAction));
            }

            Id = recordAction.Id;
            Description = recordAction.Description;
            State = recordAction.State;
            RecordAgendaItemId = recordAction.RecordAgendaItem.Id;
            UseMeetingsSecurityClassification = recordAction.InheritMeetingsSecurity;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRecordActionViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public UpdateRecordActionViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="RecordAction"/> being edited.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the description for the action.
        /// </summary>
        [Required]
        [MaxLength(BaseAction.DescriptionMaxLength, ErrorMessage = "The {0} field cannot exceed {1} characters.")]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the state of the action.
        /// </summary>
        [Required]
        [EnumDataType(typeof(AgendaItemElementState))]
        public AgendaItemElementState State { get; set; }

        /// <summary>
        /// Gets the ID of the <see cref="RecordAgendaItem"/> the action is for.
        /// </summary>
        public int RecordAgendaItemId { get; }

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
