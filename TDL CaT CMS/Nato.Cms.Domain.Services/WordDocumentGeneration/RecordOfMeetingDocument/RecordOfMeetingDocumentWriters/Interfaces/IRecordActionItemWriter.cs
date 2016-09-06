using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.
    Interfaces
{
    /// <summary>
    /// Interface for a writer of <see cref="RecordActionItem"/>s.
    /// </summary>
    public interface IRecordActionItemWriter : INatoReportContentWriter<RecordActionItem>
    {
    }
}
