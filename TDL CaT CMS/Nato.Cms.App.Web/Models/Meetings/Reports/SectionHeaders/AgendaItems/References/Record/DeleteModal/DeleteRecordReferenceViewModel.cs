using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Record.DeleteModal
{
    /// <summary>
    /// View model for deleting an <see cref="RecordReference"/>.
    /// </summary>
    public class DeleteRecordReferenceViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteRecordReferenceViewModel"/> class.
        /// </summary>
        /// <param name="recordReference">Item the user is attempting to delete.</param>
        public DeleteRecordReferenceViewModel(RecordReference recordReference)
        {
            Id = recordReference.Id;
            DocumentNumberForRevision = recordReference.Revision.DocumentNumberForRevision;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteRecordReferenceViewModel"/> class.
        /// </summary>
        /// <remarks>Constructor used for MVC model binding.</remarks>
        public DeleteRecordReferenceViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="RecordReference"/> being deleted.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets the document number of the revision.
        /// </summary>
        [DisplayName("Revision")]
        public string DocumentNumberForRevision { get; private set; }
    }
}
