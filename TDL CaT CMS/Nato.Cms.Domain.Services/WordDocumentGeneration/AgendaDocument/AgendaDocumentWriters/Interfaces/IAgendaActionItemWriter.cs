using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces
{
    /// <summary>
    /// Interface for a writer of <see cref="AgendaActionItem"/>s.
    /// </summary>
    internal interface IAgendaActionItemWriter : INatoReportContentWriter<AgendaActionItem>
    {
    }
}
