using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Record.UpdateModal
{
    /// <summary>
    /// View model for updating a <see cref="RecordReference"/>.
    /// </summary>
    public class UpdateRecordReferenceViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRecordReferenceViewModel"/> class.
        /// </summary>
        /// <param name="recordReference">Reference being updated.</param>
        public UpdateRecordReferenceViewModel(RecordReference recordReference)
        {
            if (recordReference == null)
            {
                throw new ArgumentNullException(nameof(recordReference));
            }

            Id = recordReference.Id;
            DocumentNumberForRevision = recordReference.Revision.DocumentNumberForRevision;
            State = recordReference.State;
            RecordAgendaItemId = recordReference.RecordAgendaItem.Id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRecordReferenceViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public UpdateRecordReferenceViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="RecordReference"/> being edited.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets the revision document number for the reference.
        /// </summary>
        [DisplayName("Document Number")]
        public string DocumentNumberForRevision { get; private set; }

        /// <summary>
        /// Gets or sets the state of the reference.
        /// </summary>
        [Required]
        [EnumDataType(typeof(AgendaItemElementState))]
        public AgendaItemElementState State { get; set; }

        /// <summary>
        /// Gets the ID of the <see cref="RecordAgendaItem"/> the reference belongs to.
        /// </summary>
        public int RecordAgendaItemId { get; }
    }
}
