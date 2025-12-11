using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    /// <summary>
    /// Interface for models representing a <see cref="BaseReference"/> in a report.
    /// </summary>
    public interface IReferencePreviewModel : IStyleableReportElement
    {
        int Id { get; }
        /// <summary>
        /// Gets the position of the item.
        /// </summary>
        int Position { get; }

        /// <summary>
        /// Gets the document number of the referenced revision.
        /// </summary>
        string RevisionDocumentNumber { get; }

        /// <summary>
        /// Gets the data store ID of the reference.
        /// </summary>
        int ReferenceId { get; }
    }
}
